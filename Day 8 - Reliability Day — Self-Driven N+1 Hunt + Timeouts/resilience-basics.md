# Resilience Basics

`GET /api/dashboard` calls two internal services at once. One of them is slow. The request has to neither hang nor return a bare 500.

The setup is just a simulation which i used timeouts and a configuration to simply force an issue of an upstream.

## The setup

| Upstream | Behaviour |
|---|---|
| `GET /internal/task-stats` | Healthy - real counts from the DB |
| `GET /internal/user-activity?delayMs=` | Stalls on demand, so the timeout can be tripped |

Both live in `InternalServicesController`. They run in-process but are reached over real HTTP, so the dashboard treats them like any other upstream.

## Files to look at
```bash
Day 7 - Testing — Graded Suite (Moq as Reference)/
└── TaskBoard.Api
    ├── Program.cs                 # Internal service http timemout configuration
    ├── Controllers/
    │   └── DashboardController.cs  # Entry point to simulate the resilience
    │   └── InternalServicesController.cs  # Mock internal service upstream
    └── Services/
        ├── DashboardService.cs/ # Where we call InternalServiceController via http
```


## The three pieces

**1. HttpClient timeout** - each upstream gets its own named client with a hard ceiling:

```csharp
builder.Services.AddHttpClient(DashboardService.UserActivityClient, client =>
{
    client.BaseAddress = internalBaseAddress;
    client.Timeout = internalTimeout;   // 2s, from appsettings
});
```

The request cannot outlast this, no matter what the upstream does.

**2. CancellationToken** - the action binds `HttpContext.RequestAborted` and passes it down to both HTTP calls, to the JSON read, and into the slow upstream's `Task.Delay`. If the caller hangs up, work stops on both sides instead of sleeping out the delay.

**3. Graceful fallback** - a timed-out upstream degrades to a section with `Status: TimedOut` and `Data: null`, rather than throwing:

```csharp
catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
{
    return new DashboardSection<T>(SourceStatus.TimedOut, default, $"Timed out after ...");
}
```

The filter is the point. `HttpClient.Timeout` and a client disconnect both throw `OperationCanceledException`. Catching it bare means someone who closed their browser still gets a fallback dashboard assembled for them. The filter separates the two:

- **timeout** - caller is still waiting, so degrade and return partial data
- **caller hung up** - let it propagate and abort

## Behaviour

| Case | Status | Body |
|---|---|---|
| Both upstreams answer | 200 | Full data, `degraded: false` |
| One times out | 200 | Partial data, `degraded: true`, failed section says why |
| Both fail | 503 | Structured body naming both failures |

Never a bare 500, and never longer than the 2s client timeout.

Degraded response:

```json
{
  "success": true,
  "message": "Partial results - one internal service did not respond in time.",
  "data": {
    "degraded": true,
    "taskStats": { "status": "Ok", "data": { "totalTasks": 185176 } },
    "userActivity": { "status": "TimedOut", "data": null, "note": "Timed out after 2s." },
    "elapsedMs": 2013
  }
}
```

`elapsedMs` tracking the 2s timeout instead of the 5s upstream delay is the proof it did not hang.

## Testing

Run the `http` launch profile - under `https`, `UseHttpsRedirection` 307s the self-call and drags dev-cert validation into it.

```
# one upstream times out at 2s -> 200, degraded
GET http://localhost:5273/api/dashboard

# upstream answers in time -> 200, both sections Ok
GET http://localhost:5273/api/dashboard?upstreamDelayMs=200

# both upstreams dead -> 503
# point InternalServices:BaseAddress at an unused port, 

```

### 1900 ms request = all upstream returns success
![alt text](./images/image-5.png)


### 2000 ms request = userActivity upstream timesout
![alt text](./images/image-4.png)


## Takeaway

A timeout on its own only stops the hang. It still surfaces as an exception, which is a 500 unless something catches it.

The three pieces have to work together: the **timeout** bounds the wait, the **cancellation token** makes the bound real end to end, and the **fallback** turns the resulting exception into a useful partial answer. Drop any one and the endpoint either hangs or 500s.

Also: sections carry `Data: null` unless `Status` is `Ok`, so a caller can always tell real data from a fallback. Degraded responses that quietly look like healthy ones are worse than errors.
