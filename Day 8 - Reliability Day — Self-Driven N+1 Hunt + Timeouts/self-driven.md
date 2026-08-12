# Self-Driven N+1 Hunt

Recreated the per-row query loop I debugged at Time Clock (70,000 calls) but did 180k+ calls here for better benchmark, found it with EF command logging, and fixed it with a batched cursor fetch + AsNoTracking().

## The N+1

`FetchAllTasksofAllUsers()` fetched every task, then hit the user repository once per task:

```csharp
var allTasks = await _repository.GetAll();

foreach (var task in allTasks)
{
    // one query per row
    var user = await _userRepository.GetById(task.AssignedUserId.Value);
}
```

## Files to look at
```bash
Day 7 - Testing — Graded Suite (Moq as Reference)/
└── TaskBoard.Api
    ├── Program.cs                 # Injected QueryInterceptor to DBContxt config
    ├── Controllers/
    │   └── TaskItemsController.cs  # LoopFetchTaskItems()
    └── Services/
        ├── TaskItemService.cs/ # FetchAllTasksofAllUsers() and FetchAllTasksofAllUsersV2()
```


## The fix

`FetchAllTasksofAllUsersV2()`:

- **Batch fetch** - users in pages of 500, their tasks in pages of 5,000, joined in memory via a dictionary instead of one round trip per row.
- **Keyset cursor** - (`WHERE Id > @lastId ORDER BY Id`) instead of `Skip()`/`Take()`, so each page costs the same instead of getting slower with depth.
- **AsNoTracking()** - read-only query, so there's no reason to build change-tracker entries for 185k entities.

## Proof

Query counts from a `DbCommandInterceptor` counting executed commands. Same dataset both runs: 40 users, 185,176 tasks.

| | Queries | Elapsed |
|---|---:|---:|
| V1 - N+1 | 185,177 | 91,919 ms |
| V2 - batched + `AsNoTracking` | 41 | 3,073 ms |
| | **4,516× fewer** | **30× faster** |

non-optimized: <br/>
![alt text](./images/image-2.png)

optimized: <br/>
![alt text](./images/image-3.png)

## Takeaway

Query count is the honest metric. The 30× time drop depends on this machine and this dataset; 185,177 to 41 is structural and holds anywhere.

Batch sizes set the V2 number - 500 users / 5,000 tasks per page. Worth stating whenever the count is quoted.
