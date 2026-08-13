# Index Benchmark: TaskItems.AssignedUserId

Testing whether `IX_TaskItems_AssignedUserId` actually speeds up a filtered query, using a large, deliberately skewed dataset.

**Resolved Issue Summary**: See [v2](./taskboard-index-measurement-query-v2.md),

## Setup

- 700,000 `TaskItems` across 40 users
- User `Id = 1` holds 210,650 tasks (30%); the other 39 users share the remaining 489,350 (70%)
- Benchmark query: `WHERE AssignedUserId != 1` — matches the 70% majority

## Commands

```
cd "Day 4 - SQL II — Indexes, Built and Proven/TaskBoard.Seeder"
dotnet run -- seed [--count=<n>] [--force]
dotnet run -- measure-query
```

## Task distribution per user

![Task counts per user](./images/image-2.png)

## Results

**Before index** (`IX_TaskItems_AssignedUserId` dropped) — 5,879 ms for 489,350 rows
![Before index](./images/image-3.png)

**After index** (recreated) — 4,919 ms for 489,350 rows
![After index](./images/image-4.png)

## Findings

~12% faster with the index in place. Results also carry some noise from OS/SQLite page-cache warmth between runs and the EF Core ORM, not just the index itself.
