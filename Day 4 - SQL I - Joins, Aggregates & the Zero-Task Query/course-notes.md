# Querying Data from PostgreSQL — Course Summary

![alt text](image.png)

## Topics

1. **[Course Overview](#1-course-overview)**
    - What the course covers and why SQL/Postgres matter.

2. **[Understanding the Relational Model](#2-understanding-the-relational-model)** 
    - Tables, columns, rows, and how primary/foreign keys link tables together.

3. **[SELECTing Your Data](#3-selecting-your-data)** 
    - Basic query shape, `SELECT`/`FROM`, wildcards, aliasing, and `DISTINCT`.
   `SELECT col1, col2 FROM table;` · `SELECT DISTINCT col FROM table;`

4. **[Limiting Your Results (the `WHERE` clause)](#4-limiting-your-results-the-where-clause)** 
    - Filtering rows with comparison operators, `LIKE` pattern matching, `NULL` checks, and `AND`/`OR`/`BETWEEN`/`IN`.
   `WHERE col = 'value'` · `WHERE col LIKE 'Fort%'` · `WHERE col IS NOT NULL` · `WHERE col BETWEEN 1 AND 10`
   
5. **[Joining for Further Insight](#5-joining-for-further-insight)** 
    - Combining multiple tables via shared keys: inner, left/right outer, and full outer joins, plus lookup tables.
   `INNER JOIN t ON a.id = t.id` · `LEFT JOIN t ON ...` · `FULL OUTER JOIN t ON ...`

6. **[Presenting and Aggregating Your Results](#6-presenting-and-aggregating-your-results)** 
    - Sorting with `ORDER BY`, summarizing with `COUNT`/`SUM`/`AVG`/`MIN`/`MAX`, grouping with `GROUP BY`, and filtering groups with `HAVING`.
   `ORDER BY col DESC` · `GROUP BY col` · `HAVING AVG(col) > 15`

7. **[Final Summary / Key Takeaways](#7-final-summary--key-takeaways)** 
    - Quick-reference recap of every keyword covered in the course.
