-- =====================================================================
--  Каталог учебных материалов — схема БД
--  База: gdz_db (PostgreSQL 14+)
--  Запускать в pgAdmin: Query Tool, подключившись к базе gdz_db.
--  Скрипт можно запускать повторно: сначала удаляет старые таблицы.
-- =====================================================================

DROP TABLE IF EXISTS tasks;
DROP TABLE IF EXISTS textbooks;
DROP TABLE IF EXISTS subjects;

-- ---------------------------------------------------------------------
-- 1. Предметы (справочник)
-- ---------------------------------------------------------------------
CREATE TABLE subjects (
    id    INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,   -- суррогатный PK
    name  VARCHAR(100) NOT NULL UNIQUE,                   -- «Математика»: два одинаковых предмета не нужны
    slug  VARCHAR(50)  NOT NULL UNIQUE                    -- «math»: короткий код для ссылок и папок с картинками
);

-- ---------------------------------------------------------------------
-- 2. Учебники
--    Связь subjects 1:N textbooks (у предмета много учебников,
--    у учебника ровно один предмет).
-- ---------------------------------------------------------------------
CREATE TABLE textbooks (
    id          INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    subject_id  INT NOT NULL                              -- участие обязательное: учебник без предмета не бывает
                REFERENCES subjects(id)
                ON DELETE RESTRICT,                       -- RESTRICT: нельзя удалить предмет, пока у него есть учебники.
                                                          -- Иначе можно случайно потерять весь каталог по предмету.
    title       VARCHAR(200) NOT NULL CHECK (title <> ''),
    author      VARCHAR(200) NOT NULL,
    year        INT CHECK (year >= 1900 AND year <= 2100),-- NULL допустим (год неизвестен), но мусор вроде 20019 — нет
    cover_url   VARCHAR(300),                             -- необязательный атрибут → NULL
    created_at  TIMESTAMPTZ NOT NULL DEFAULT now()        -- для аудита
);

-- ---------------------------------------------------------------------
-- 3. Задания
--    Связь textbooks 1:N tasks.
--    Контент задания — JSONB: его структура зависит от типа
--    (картинка или HTML), поэтому это осознанная денормализация.
-- ---------------------------------------------------------------------
CREATE TABLE tasks (
    id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    textbook_id   INT NOT NULL
                  REFERENCES textbooks(id)
                  ON DELETE CASCADE,                      -- CASCADE: задание без учебника бессмысленно,
                                                          -- удалили учебник — удаляются и его задания.
    task_number   VARCHAR(20) NOT NULL CHECK (task_number <> ''),  -- строка, т.к. бывают номера «12а», «3.14»
    content_json  JSONB NOT NULL
                  CHECK (content_json ? 'type'),          -- в JSON обязательно должен быть ключ "type"
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now(),

    -- Номер задания уникален в пределах учебника:
    -- «№5» может быть и в алгебре, и в физике, но не дважды в одной книге.
    CONSTRAINT uq_tasks_textbook_number UNIQUE (textbook_id, task_number)
);

-- ---------------------------------------------------------------------
-- 4. Индексы
-- ---------------------------------------------------------------------

-- PostgreSQL НЕ создаёт индекс на внешний ключ автоматически.
-- textbooks.subject_id участвует в JOIN с subjects, в запросах вида
-- «учебники предмета» (WHERE subject_id = ...) и в проверке ON DELETE RESTRICT
-- (при удалении предмета БД ищет, есть ли у него учебники).
CREATE INDEX idx_textbooks_subject ON textbooks(subject_id);

-- Индекс на tasks(textbook_id) отдельно НЕ нужен:
-- ограничение UNIQUE (textbook_id, task_number) уже создало составной индекс,
-- а textbook_id стоит в нём первым — он работает и для WHERE textbook_id = ...

-- GIN-индекс ускоряет JSONB-операторы @>, ?, ?&
-- (например, «все задания типа image»). На 13 строках не обязателен,
-- но при тысячах заданий без него будет полный перебор таблицы.
CREATE INDEX idx_tasks_content ON tasks USING GIN (content_json);
