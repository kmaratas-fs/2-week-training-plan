## Take Home Recording Base Line Assessments


1. SQL - Read & Fix a Broken Report
Video Link: https://drive.google.com/file/d/1Q9-AhQ52tfqAp07GSJJyXw-Db6o3wQXQ/view?usp=sharing <br/>
2. Assessment Link: https://cliq.zoho.com/company/840183019/chats/1424577063280035486/messages/1785736284191_132173870930 

No. 1 Answer:
![alt text](image-3.png)

No. 2 Answer:
```sql
SELECT
  u.name
  COUNT(t.id) as open_tasks
FROM 
  Users as u
LEFT JOIN
  TaskItems as t
  ON t.AssignedUserId = u.id 
  AND t.Status != 'Done'
GROUP BY
  u.name;
```

No. 3 Answer: <br/>
![alt text](image-4.png)