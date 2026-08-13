-- All of the queries are what i used for querying the postgreSQL database. 
-- The queries are just references, did not execute it using this file

-- SELECT COUNT(*) AS total_tasks FROM "TaskItems";

-- SELECT
--   u."Name",
--   COUNT(t."Id") AS task_count
-- FROM "Users" AS u
-- LEFT JOIN "TaskItems" AS t ON u."Id" = t."AssignedUserId"
-- GROUP BY u."Name"
-- ORDER BY task_count DESC;


-- -- Index Creation
-- CREATE INDEX "IX_TaskItems_User_Status_CreatedAt"
-- ON "TaskItems" ("AssignedUserId", "Status", "CreatedAt");


-- -- Index Confirmation
-- SELECT indexname, indexdef
-- FROM pg_indexes
-- WHERE tablename = 'TaskItems';

-- -- Benchmarking query
-- EXPLAIN (ANALYZE, BUFFERS)
-- SELECT *
-- FROM "TaskItems"
-- WHERE "Status" = 'Done' AND "AssignedUserId" = 3
-- ORDER BY "Id"
-- LIMIT 1000;
