-- =====================================================================
--  Тестовые данные: 3 предмета, 5 учебников, 13 заданий.
--  У учебников разное количество заданий (5, 3, 2, 3, 0).
--  id не указываем — их выдаёт IDENTITY; ссылки ищем по slug/названию.
-- =====================================================================

BEGIN;

INSERT INTO subjects (name, slug) VALUES
    ('Математика',   'math'),
    ('Русский язык', 'russian'),
    ('Физика',       'physics');

INSERT INTO textbooks (subject_id, title, author, year) VALUES
    ((SELECT id FROM subjects WHERE slug = 'math'),    'Математика. 5 класс',   'Виленкин Н.Я.',    2021),
    ((SELECT id FROM subjects WHERE slug = 'math'),    'Алгебра. 7 класс',      'Макарычев Ю.Н.',   2019),
    ((SELECT id FROM subjects WHERE slug = 'russian'), 'Русский язык. 6 класс', 'Ладыженская Т.А.', 2020),
    ((SELECT id FROM subjects WHERE slug = 'physics'), 'Физика. 7 класс',       'Пёрышкин А.В.',    2022),
    ((SELECT id FROM subjects WHERE slug = 'math'),    'Геометрия. 7–9 класс',  'Атанасян Л.С.',    2023);
    -- у «Геометрии» пока нет заданий — видно, как работает LEFT JOIN (task_count = 0)

-- --- Математика. 5 класс: 5 заданий (картинки + HTML) ---
INSERT INTO tasks (textbook_id, task_number, content_json)
SELECT t.id, v.num, v.content::jsonb
FROM textbooks t
CROSS JOIN (VALUES
    ('1',  '{"type":"image","image_url":"/content/math5/1.svg","alt":"Задание 1"}'),
    ('2',  '{"type":"image","image_url":"/content/math5/2.svg","alt":"Задание 2"}'),
    ('3',  '{"type":"html","html":"<div><p>Найдите значение выражения: 48 · 5 + 260 : 4</p><p>1) 48 · 5 = 240</p><p>2) 260 : 4 = 65</p><p>3) 240 + 65 = 305</p><p><b>Ответ:</b> 305</p></div>"}'),
    ('4',  '{"type":"html","html":"<div><p>Периметр квадрата 36 см. Найдите его площадь.</p><p>Сторона: 36 : 4 = 9 (см)</p><p>Площадь: 9 · 9 = 81 (см²)</p><p><b>Ответ:</b> 81 см²</p></div>"}'),
    ('12а','{"type":"image","image_url":"/content/math5/12a.svg","alt":"Задание 12а"}')
) AS v(num, content)
WHERE t.title = 'Математика. 5 класс';

-- --- Алгебра. 7 класс: 3 задания ---
INSERT INTO tasks (textbook_id, task_number, content_json)
SELECT t.id, v.num, v.content::jsonb
FROM textbooks t
CROSS JOIN (VALUES
    ('1', '{"type":"html","html":"<div><p>Решите уравнение: 3x − 7 = 11</p><p>3x = 11 + 7</p><p>3x = 18</p><p>x = 6</p><p><b>Ответ:</b> x = 6</p></div>"}'),
    ('2', '{"type":"html","html":"<div><p>Упростите: 2(a + 3) − 4a</p><p>= 2a + 6 − 4a = −2a + 6</p><p><b>Ответ:</b> 6 − 2a</p></div>"}'),
    ('3', '{"type":"image","image_url":"/content/algebra7/3.svg","alt":"Задание 3"}')
) AS v(num, content)
WHERE t.title = 'Алгебра. 7 класс';

-- --- Русский язык. 6 класс: 2 задания ---
INSERT INTO tasks (textbook_id, task_number, content_json)
SELECT t.id, v.num, v.content::jsonb
FROM textbooks t
CROSS JOIN (VALUES
    ('5',  '{"type":"html","html":"<div><p>Спишите, вставляя пропущенные буквы:</p><p>Пр<b>и</b>морский город, пр<b>е</b>красный день, пр<b>и</b>шёл домой.</p><p>Приставка <b>при-</b> — приближение; <b>пре-</b> — «очень».</p></div>"}'),
    ('17', '{"type":"html","html":"<div><p>Разберите слово по составу: <i>подснежник</i></p><p>под- (приставка), -снеж- (корень), -ник (суффикс), нулевое окончание.</p></div>"}')
) AS v(num, content)
WHERE t.title = 'Русский язык. 6 класс';

-- --- Физика. 7 класс: 3 задания ---
INSERT INTO tasks (textbook_id, task_number, content_json)
SELECT t.id, v.num, v.content::jsonb
FROM textbooks t
CROSS JOIN (VALUES
    ('1', '{"type":"html","html":"<div><p>Автомобиль проехал 120 км за 2 ч. Найдите скорость.</p><p>v = s / t = 120 км / 2 ч = 60 км/ч</p><p><b>Ответ:</b> 60 км/ч</p></div>"}'),
    ('2', '{"type":"image","image_url":"/content/physics7/2.svg","alt":"Задание 2"}'),
    ('3', '{"type":"html","html":"<div><p>Найдите массу бруска объёмом 0,002 м³ из алюминия (ρ = 2700 кг/м³).</p><p>m = ρ · V = 2700 · 0,002 = 5,4 кг</p><p><b>Ответ:</b> 5,4 кг</p></div>"}')
) AS v(num, content)
WHERE t.title = 'Физика. 7 класс';

COMMIT;
