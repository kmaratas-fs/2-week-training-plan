# Index Benchmark v2: Composite Index on PostgreSQL

Replaces [v1](./taskboard-index-measurement-query.md) base from issue summary, which measured cache noise instead of the index. Seeded with `TaskBoard.Seeder`; all measurement done in pgAdmin. 

## Setup

- 300,000 `TaskItems` across 1,000 users on PostgreSQL
- Two heavy users hold 100,000 each; the other 998 share ~100 tasks each
- Benchmark targets `AssignedUserId = 3`, a light user - a selective lookup is where an index pays off

## Query

```sql
EXPLAIN (ANALYZE, BUFFERS)
SELECT * FROM "TaskItems"
WHERE "Status" = 'Done' AND "AssignedUserId" = 3
ORDER BY "Id" LIMIT 1000;
```

Full script in [query.sql](./query.sql).

## Before index

![EXPLAIN ANALYZE before the index: Parallel Seq Scan, 79.441 ms](./images/explain-before-index.png)

`Parallel Seq Scan` with `Rows Removed by Filter: 99990` across 3 workers - the whole 300k table read to return 29 rows. **79.441 ms, 5,682 buffers.**

## After index

```sql
CREATE INDEX "IX_TaskItems_User_Status_CreatedAt"
ON "TaskItems" ("AssignedUserId", "Status", "CreatedAt");
```

![EXPLAIN ANALYZE after the index: Bitmap Index Scan, 2.201 ms](./images/explain-after-index.png)

`Bitmap Index Scan` with both columns in `Index Cond` - straight to the 29 matching rows, nothing discarded. **2.201 ms, 33 buffers.**

## Results

| | Before | After | Change |
|---|---|---|---|
| Execution time | 79.441 ms | 2.201 ms | **36x faster** |
| Plan | Parallel Seq Scan | Bitmap Index Scan | seek, not scan |
| Buffers | 5,682 | 33 | ~99.5% less I/O |

## Findings

- **The plan is the proof, not the clock.** Timings drift with cache warmth; `Seq Scan` -> `Bitmap Index Scan` doesn't. This is what v1 was missing.
- **Selectivity decides whether an index helps.** User 3 holds ~100 of 300,000 rows. Against a 100k-row heavy user, Postgres would scan anyway.
- **Column order matters.** `(AssignedUserId, Status, CreatedAt)` leads with the two equality filters so both narrow the search, leaving `CreatedAt` for ordering. Put `CreatedAt` in the middle and `Status` sits behind a column the query doesn't constrain.
- **Planning time rose** 0.129 ms → 1.776 ms - negligible here, but a reason not to index everything.
