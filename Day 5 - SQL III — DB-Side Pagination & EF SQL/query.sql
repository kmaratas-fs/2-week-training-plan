-- SELECT
--   u.Name,
--   COUNT(t.id) AS task_count
-- FROM
--   Users as u
-- LEFT JOIN
--   TaskItems as t ON u.id = t.AssignedUserId
-- GROUP BY
--   u.Name;

-- DROP INDEX IF EXISTS IX_TaskItems_Status;

-- DROP INDEX IF EXISTS IX_TaskItems_AssignedUserId;

SELECT COUNT(*) AS total_count FROM TaskItems;

-- CREATE INDEX IX_TaskItems_AssignedUserId ON TaskItems (AssignedUserId);

-- PRAGMA index_list('TaskItems');