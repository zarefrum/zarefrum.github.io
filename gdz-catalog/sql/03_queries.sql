-- =====================================================================
--  Проверочные запросы (раздел 6.3 задания).
--  Выполнять по одному: выделить запрос мышкой → F5 в pgAdmin.
-- =====================================================================

-- 1) JOIN: «учебник → его задания»
SELECT t.title  AS textbook,
       s.name   AS subject,
       tk.task_number
FROM textbooks t
JOIN subjects s ON s.id = t.subject_id
JOIN tasks   tk ON tk.textbook_id = t.id
ORDER BY t.id, tk.id;

-- 2) Извлечение поля из JSONB через ->>  (->> возвращает текст, -> вернул бы JSONB)
SELECT id,
       task_number,
       content_json ->> 'type'      AS content_type,
       content_json ->> 'image_url' AS image_url      -- у HTML-заданий будет NULL
FROM tasks
ORDER BY id;

-- 3) Агрегат: количество заданий по учебникам.
--    LEFT JOIN, чтобы учебник без заданий («Геометрия») тоже попал в результат с 0.
SELECT t.id, t.title, COUNT(tk.id) AS task_count
FROM textbooks t
LEFT JOIN tasks tk ON tk.textbook_id = t.id
GROUP BY t.id, t.title
ORDER BY t.id;

-- 4) Фильтр по JSONB через @>: все задания типа «image»
SELECT id, task_number, content_json ->> 'image_url' AS image_url
FROM tasks
WHERE content_json @> '{"type":"image"}';


-- =====================================================================
--  Дополнительно — для защиты (показать, что ограничения работают)
-- =====================================================================

-- 5) Сколько заданий каждого типа (GROUP BY по полю JSONB)
SELECT content_json ->> 'type' AS content_type, COUNT(*) AS cnt
FROM tasks
GROUP BY content_json ->> 'type';

-- 6) План запроса с GIN-индексом.
--    На маленькой таблице PostgreSQL может выбрать Seq Scan — это нормально,
--    перебрать 13 строк быстрее, чем читать индекс. SET отключает перебор для демонстрации.
SET enable_seqscan = off;
EXPLAIN SELECT * FROM tasks WHERE content_json @> '{"type":"image"}';
SET enable_seqscan = on;

-- 7) UNIQUE: второй «№1» в том же учебнике → ошибка duplicate key
-- INSERT INTO tasks (textbook_id, task_number, content_json)
-- VALUES ((SELECT id FROM textbooks WHERE title = 'Алгебра. 7 класс'), '1', '{"type":"html","html":"x"}');

-- 8) CHECK: JSON без ключа "type" → ошибка violates check constraint
-- INSERT INTO tasks (textbook_id, task_number, content_json)
-- VALUES ((SELECT id FROM textbooks WHERE title = 'Алгебра. 7 класс'), '99', '{"html":"x"}');

-- 9) ON DELETE RESTRICT: удалить предмет, у которого есть учебники → ошибка
-- DELETE FROM subjects WHERE slug = 'physics';

-- 10) ON DELETE CASCADE внутри транзакции с откатом (данные не пострадают)
BEGIN;
DELETE FROM textbooks WHERE title = 'Физика. 7 класс';
SELECT COUNT(*) AS physics_tasks_left            -- 0: задания удалились каскадом
FROM tasks tk JOIN textbooks t ON t.id = tk.textbook_id
WHERE t.title = 'Физика. 7 класс';
ROLLBACK;                                        -- всё вернулось как было
