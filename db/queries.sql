SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

SELECT 
    t.number,
    t.title,
    s.name AS site_name,
    t.status,
    t.created_at
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
ORDER BY t.created_at DESC;

SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;

SELECT 
    t.number,
    t.title,
    t.status,
    u.surname || ' ' || u.name AS assignee_name
FROM tickets AS t
LEFT JOIN users AS u ON u.id = t.assignee_user_id
ORDER BY t.created_at DESC;