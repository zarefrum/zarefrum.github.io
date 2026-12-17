# Каталог учебных материалов

Самостоятельная работа «Основы проектирования баз данных»:
**ER-модель → SQL (PostgreSQL + JSONB) → веб-приложение на ASP.NET (C#)**.

Три уровня навигации: **учебники → номера заданий → контент задания** (картинка или HTML из поля JSONB).
Выполнены разделы 1–7.7 задания.

![Главная](docs/screenshots/1-main.png)

## Что где лежит

```
gdz-catalog/
├── docs/
│   ├── ER.md                 ← ER-диаграмма (GitHub рисует её прямо в браузере)
│   ├── er-diagram.drawio     ← она же для draw.io
│   └── screenshots/          ← скриншоты
├── sql/
│   ├── 01_schema.sql         ← CREATE TABLE, ключи, CHECK, UNIQUE, индексы
│   ├── 02_data.sql           ← тестовые данные: 5 учебников, 13 заданий
│   └── 03_queries.sql        ← проверочные SELECT (JOIN, ->>, COUNT, @>)
├── GdzWeb/                   ← приложение ASP.NET (minimal API)
│   ├── Program.cs            ← три страницы: /, /textbooks/{id}, /tasks/{id}
│   ├── Models/               ← Subject, Textbook, TaskItem
│   ├── Data/Repository.cs    ← все SQL-запросы приложения
│   ├── appsettings.json      ← строка подключения к БД
│   └── wwwroot/content/      ← картинки заданий
└── ЗАЩИТА.md                 ← разбор решений и ответы на вопросы преподавателя
```

---

## Как запустить (Windows)

### 0. Что нужно установить один раз

| Программа | Где взять |
|---|---|
| PostgreSQL + pgAdmin | <https://www.postgresql.org/download/windows/>: в установщике оставь галочку pgAdmin. **Запомни пароль**, который зададишь пользователю `postgres`. |
| .NET 8 SDK | <https://dotnet.microsoft.com/download/dotnet/8.0>: пункт «SDK», x64 |
| Git (необязательно) | <https://git-scm.com/download/win> |

Проверка: открой «Командную строку» и набери `dotnet --version`. Должно вывести `8.x.x`.

### 1. Скачать проект

Проект лежит в папке `gdz-catalog` репозитория <https://github.com/zarefrum/zarefrum.github.io>.

1. На странице репозитория нажми зелёную кнопку **Code → Download ZIP**.
2. Распакуй архив и **скопируй из него папку `gdz-catalog`** в `C:\gdz-catalog`.

Дальше все пути указаны относительно `C:\gdz-catalog`.

### 2. Создать базу в pgAdmin

1. Открой **pgAdmin** и раскрой слева *Servers → PostgreSQL* (введи пароль).
2. ПКМ по **Databases → Create → Database…**, в поле *Database* впиши `gdz_db` и нажми **Save**.
3. ПКМ по `gdz_db` → **Query Tool**.
4. Кнопка 📂 (*Open File*) → `sql\01_schema.sql` → **F5** (Execute). Таблицы созданы.
5. Открой `sql\02_data.sql` → **F5**. Данные загружены.
6. Открой `sql\03_queries.sql`, выдели мышкой один запрос и нажми **F5**: внизу появится результат.

### 3. Указать пароль от PostgreSQL

Открой `GdzWeb\appsettings.json` в Блокноте. Если при установке ты задал пароль не `postgres`, поменяй его здесь:

```json
"Gdz": "Host=localhost;Port=5432;Database=gdz_db;Username=postgres;Password=ТВОЙ_ПАРОЛЬ"
```

### 4. Запустить приложение

В командной строке:

```bat
cd C:\gdz-catalog\GdzWeb
dotnet run
```

Когда появится `Now listening on: http://localhost:5000`, открой в браузере **<http://localhost:5000>**.
Чтобы остановить, нажми **Ctrl+C** в окне командной строки.

> Если удобнее Visual Studio: открой `GdzWeb\GdzWeb.csproj` и нажми ▶ (зелёный треугольник). Браузер откроется сам.

### Если что-то не так

| Ошибка | Что делать |
|---|---|
| `password authentication failed for user "postgres"` | неверный пароль в `appsettings.json` (шаг 3) |
| `database "gdz_db" does not exist` | не создана база (шаг 2) |
| `relation "textbooks" does not exist` | не выполнен `01_schema.sql` в базе **gdz_db** (Query Tool надо открыть именно на ней) |
| `'dotnet' не является внутренней командой` | не установлен .NET SDK, или после установки нужно перезапустить командную строку |
| Порт 5000 занят | `dotnet run --urls http://localhost:5050` |

---

## Что показать преподавателю (порядок демонстрации)

1. **ER-диаграмма:** файл `docs/ER.md` на GitHub или `er-diagram.drawio` в draw.io. 3 сущности, две связи 1:N, PK/FK подписаны.
2. **SQL-скрипт:** `sql/01_schema.sql`. Пройтись по PK, FK с `ON DELETE`, `CHECK`, `UNIQUE`, индексам; у каждого решения есть комментарий «почему».
3. **Запросы в pgAdmin:** `sql/03_queries.sql`, запросы 1–4 (JOIN, `->>`, `COUNT`, `@>`). Для бонуса: запросы 7–10 показывают, что ограничения реально срабатывают.
4. **Приложение:** `http://localhost:5000`
   * главная → список учебников (уровень 1);
   * клик по «Математика. 5 класс» → номера заданий (уровень 2);
   * клик по №1 → картинка, клик по №3 → HTML (уровень 3, контент из JSONB);
   * «Геометрия» → «пока нет заданий»; адрес `/tasks/999` → «Задание не найдено» (обработка «не найдено», п. 7.7).
5. **Безопасность (п. 7.6):** в `Data/Repository.cs` все запросы с `$1` (параметры), в `Program.cs` функция `Enc()` экранирует вывод.
6. **Классы (п. 7.7):** модели `Models/Textbook.cs`, `TaskItem.cs`, `Subject.cs`; слой данных `Data/Repository.cs`
   с методами `GetTextbooks`, `GetTasksByTextbook`, `GetTaskContent`.

Подробный разбор и ответы на вопросы: **[ЗАЩИТА.md](ЗАЩИТА.md)**.
