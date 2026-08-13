# What is an index and when do you add one

A database index helps the database find rows without scanning the entire table. For example, on 300,000 rows, an index reduced a query from **79ms to 2ms** and pages read from **5,682 to 33**.

Add an index when:
- The table is large and reads are slow.
- Queries frequently filter or sort by a column.
- The filter is selective enough to return a small portion of the table.

For multiple filters, use a **composite index**. Column order matters because the database uses columns from left to right. For example, `(AssignedUserId, Status, CreatedAt)` works well when filtering by user and status, then ordering by creation date.

The trade-off is **write cost**: indexes use disk space and add work to `INSERT`, `UPDATE`, and `DELETE`. Index deliberately based on actual queries, then verify the benefit with `EXPLAIN ANALYZE` rather than relying only on execution time.