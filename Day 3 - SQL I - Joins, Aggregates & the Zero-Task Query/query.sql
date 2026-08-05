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
