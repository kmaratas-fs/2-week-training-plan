# Query Annotation & Timing Verification (Post-Seed)

Seeded 1.2M rows instead of 100k so the before/after indexing difference is actually visible since SQLite's caching hides the gap.

Pagination: page 1, pageSize 1000 (rows returned).

## Row count check:
![SELECT COUNT(*) returning 1,200,010 rows](./images/row-count-check.png)

## Annotation

Both mechanisms are required by the Day 5 plan:

1. **ToQueryString()** - TaskItemService logs the SQL for the filtered and paginated queries without executing them. These appear as ``[Query]`` and ``[Pagination Query]`` and include .param set lines for direct SQLite execution.
2. **EF Core command logging** - ``Microsoft.EntityFrameworkCore.Database.Command`` logs every executed SQL statement and its elapsed time.

They are complementary: ``ToQueryString()``  cannot show the COUNT query because CountAsync() executes the query, so only EF's command log shows the generated SELECT COUNT(*) and per-query timings.

![Log output showing ToQueryString SQL and EF Executed DbCommand timings](./images/sql-annotation-log.png)

## Before Indexing
![Timing run with indexes dropped: 821 ms total](./images/timing-before-index.png)
- Total: 821 ms
- COUNT(*) query: 622 ms
- Pagination query: 3 ms
- Rows fetched: 1000

## After Indexing
![Timing run with indexes present: 348 ms total](./images/timing-after-index.png)
- Total: 348 ms
- COUNT(*) query: 191 ms
- Pagination query: 2 ms
- Rows fetched: 1000

## Findings

- Total request time dropped ~58% (821ms → 348ms), mainly from `COUNT(*)` (622ms → 191ms).
- **This does not demonstrate an index improvement.** The count was unfiltered, so SQLite still had to scan all 1.2M rows. The improvement was most likely due to page-cache warming.
- To measure the index, the query must filter on an indexed column. The endpoint now supports `?assignedUserId=` and `?status=`, applying the filters before `CountAsync()` so both the count and page queries use the same `WHERE` clause.
- A fair comparison requires controlling for cache: run each variant twice and use the second timing, or restart between runs.
