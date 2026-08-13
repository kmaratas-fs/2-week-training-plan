# Query Annotation & Timing Verification (Post-Seed)

Seeded 1.2M rows instead of 100k so the before/after indexing difference is actually visible since SQLite's caching hides the gap.

Pagination: page 1, pageSize 1000 (rows returned).

## Row count check:
![alt text](./images/image-2.png)

## Annotation
Log output showing the `[Query]` (COUNT) and `[Pagination Query]` (LIMIT/OFFSET):

![alt text](./images/image-4.png)

## Before Indexing
![alt text](./images/image.png)
- Total: 821 ms
- COUNT(*) query: 622 ms
- Pagination query: 3 ms
- Rows fetched: 1000

## After Indexing
![alt text](./images/image-1.png)
- Total: 348 ms
- COUNT(*) query: 191 ms
- Pagination query: 2 ms
- Rows fetched: 1000

## Findings
- Indexing cut total request time by ~58% (821ms -> 348ms), almost entirely from the COUNT(*) query (622ms -> 191ms).
