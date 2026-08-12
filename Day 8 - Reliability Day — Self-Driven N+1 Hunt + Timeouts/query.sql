
SELECT COUNT(*) AS total_records
FROM TaskItems;


SELECT 
  Name,
  COUNT(*) AS total_records
FROM TaskItems
JOIN Users ON TaskItems.AssignedUserId = Users.Id
GROUP BY Name;
