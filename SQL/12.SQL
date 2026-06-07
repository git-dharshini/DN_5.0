/*12. Event with Maximum Sessions
Question: List the event(s) with the highest number of sessions.*/
SELECT event_id, COUNT(session_id) AS session_count
FROM Sessions
GROUP BY event_id
ORDER BY session_count DESC
LIMIT 1;