# TaskBoard API — 2-Week Training Plan

An ASP.NET Core 9 + EF Core task-board API, built up over nine days. Each day is its own folder with the code and a short write-up of what was learned.

The API is copied forward day to day rather than evolving in place, so each folder stays a snapshot of that day's work. **Day 8 holds the newest version.**

## How to run

Needs the [.NET 9 SDK](https://dotnet.microsoft.com/download). Node 18+ for the Day 6 TypeScript exercise.

```bash
# The API (latest version)
cd "Day 8 - Reliability Day — Self-Driven N+1 Hunt + Timeouts/TaskBoard.Api"
dotnet run
```

Swagger UI: <http://localhost:5273/swagger>

The SQLite file is created and seeded with ~10 rows on first run.

```bash
# Tests
cd "Day 7 - Testing — Graded Suite (Moq as Reference)"
dotnet test

# Bulk seed, for the index benchmark (writes to Day 1's database)
cd "Day 4 - SQL II — Indexes, Built and Proven/TaskBoard.Seeder"
dotnet run -- seed --count=700000 --users=40
dotnet run -- measure-query

# TypeScript exercise
cd "Day 6 - TypeScript — Strict Mode, One Day, No Scaffold/standalone-typescript"
npm install && npm start
```

### Main endpoints

| Endpoint | What it does |
|---|---|
| `GET /api/tasks?pageNumber=&pageSize=` | Paginated task list |
| `GET /api/tasks/fetch-tasks-by-user` | N+1 demo — V1 vs V2 |
| `GET /api/dashboard` | Calls two internal services; demonstrates timeouts |
| `GET /internal/task-stats` | Healthy upstream (simulated) |
| `GET /internal/user-activity?delayMs=` | Slow upstream, stalls on demand (simulated) |

## Design decisions

**Layered: Controller → Service → Repository.** Controllers translate HTTP, services hold the logic, repositories own EF. Repositories return `IQueryable` so paging composes into one SQL statement instead of filtering in memory.

**Every response wrapped in `ApiResponse<T>`.** One shape for success and failure. `PaginatedApiResponse<T>` adds a `pagination` block, so clients never have to guess where the page metadata is. `BaseController.AssertResponse()` maps a response status to the right HTTP code in one place.

**SQLite, file-based.** Zero setup for a training repo. It's also the reason for some of the limitations below.

**DTOs, not entities, on the wire.** Mapped through extension methods in `TaskItemExtensions`, so the API contract doesn't move when the schema does.

**Strict mocks in tests.** `MockBehavior.Strict` means an unexpected call fails the test instead of quietly returning a default. `MockQueryable.Moq` supplies the async query provider that EF's `CountAsync`/`ToListAsync` need.

## Evidence: pagination

`Skip`/`Take` translate to SQL `LIMIT`/`OFFSET`, so paging happens in the database — only the requested rows come back, not the whole table.

Measured on 1.2M rows (Day 5):

| | Result |
|---|---|
| `totalCount` / `totalPages` | 1,200,010 / 1,201 at pageSize 1000 |
| Page fetch | 2–3 ms |
| `COUNT(*)` | 191–622 ms |
| Total request | 348–821 ms |

The page fetch is nearly free; the row count dominates. Full write-up: [Day 5 annotation & verification](../Day%205%20-%20SQL%20III%20—%20DB-Side%20Pagination%20&%20EF%20SQL/anotation-and-verification.md).

## Evidence: indexes

Measured on 700k rows (Day 4), `IX_TaskItems_AssignedUserId` dropped then recreated:

| | Elapsed |
|---|---|
| Before index | 5,879 ms |
| After index | 4,919 ms |

~12% faster — but see the limitations below before citing that number. Write-up: [Day 4 index measurement](../Day%204%20-%20SQL%20II%20—%20Indexes,%20Built%20and%20Proven/taskboard-index-measurement-query.md).

The stronger result is the N+1 fix on Day 8, same dataset both runs (40 users, 185,176 tasks):

| | Queries | Elapsed |
|---|---:|---:|
| V1 — N+1 | 185,177 | 91,919 ms |
| V2 — batched + `AsNoTracking` | 41 | 3,073 ms |
| | **4,516x fewer** | **30x faster** |

Query count is the honest metric there. The time drop is machine-specific; 185,177 → 41 is structural.

## Known limitations

**The index benchmark doesn't prove much.**

- The query is `WHERE AssignedUserId != 1`, which matches most of the table. A negative filter over the majority will lose to a full scan no matter what index exists — indexes pay off on *selective* equality filters.
- The index is single-column. The exercise called for a composite `(user_id, status, created_at)`.
- No query plan was captured, only wall-clock time. The same query ran in 7,915 ms cold and 3,169 ms warm - a 2.5x swing from page cache alone, which dwarfs the 12% attributed to the index. Without an `EXPLAIN`, there's no way to tell whether the index was used at all.
- The write-up describes a skewed dataset (user 1 holding 30% of rows), but the seeder now distributes tasks evenly. The numbers and the code no longer describe the same run.

**The pagination timings measure cache, not indexing.** The `COUNT(*)` has no `WHERE` clause, so it visits every row regardless of indexes. The 622 ms → 191 ms improvement is most likely SQLite page-cache warming between runs. The endpoint also has no filter parameters, so no query in it can use the `AssignedUserId` index.

**Benchmarks aren't reproducible from a clone.** The seeded databases were too large to commit, so the numbers above can't be re-checked without re-seeding.

**SQL scripts are commented out.** `query.sql` files record what was run rather than being runnable.

**Timeouts and internal services are simulated.** `InternalServicesController` fakes upstreams in-process. Real ones would bring retries, circuit breakers, and partial failures this doesn't cover.

**Nine copies of the API.** Good for showing per-day state, bad for maintenance — a fix in Day 8 doesn't reach Day 5.

**Coverage is narrow.** Tests cover pagination, filters, ordering, and approval rules. There are no integration tests and no tests around the resilience paths.
