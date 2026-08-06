# Day 4 - SQL I: Joins, Aggregates & the Zero-Task Query

**Task**: Write this query correctly: every user with their open-task count including users with zero — LEFT JOIN, filter in the ON clause, COUNT(t.id); verify with row counts on your seeded DB.


## Schema used

- `Users(Id, Name)`
- `TaskItems(Id, Status, AssignedUserId)`

**Query File:** [query.sql](query.sql). Runs against Day 1's real DB (`TaskBoard.Api/Data/db/taskboard.db`), which was extended with a `Users` table and `TaskItems.AssignedUserId` FK for this exercise.

## The query

```sql
SELECT
    u.Id,
    u.Name,
    COUNT(t.Id) AS OpenTaskCount
FROM Users u
LEFT JOIN TaskItems t
    ON t.AssignedUserId = u.Id
    AND t.Status != 'Done'
GROUP BY u.Id, u.Name
ORDER BY u.Id;
```

`COUNT(t.Id)` (not `COUNT(*)`) so unmatched rows where `t.Id` is `NULL` count as 0 instead of 1.

## Result from the seedded DB (Day 1 db)

| Id | Name | OpenTaskCount |
|---|---|---|
| 1 | Ada Lovelace | 1 |
| 2 | Alan Turing | 2 |
| 3 | Grace Hopper | 0 |
| 4 | Margaret Hamilton | 2 |
| 5 | Katherine Johnson | 0 |
| 6 | Dorothy Vaughan | 0 |
