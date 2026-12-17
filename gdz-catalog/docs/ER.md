# ER-диаграмма (нотация «воронья лапка», Crow's foot)

```mermaid
erDiagram
    SUBJECT ||--o{ TEXTBOOK : "содержит"
    TEXTBOOK ||--o{ TASK : "содержит"

    SUBJECT {
        int id PK
        varchar name UK "NOT NULL"
        varchar slug UK "NOT NULL"
    }
    TEXTBOOK {
        int id PK
        int subject_id FK "NOT NULL, ON DELETE RESTRICT"
        varchar title "NOT NULL"
        varchar author "NOT NULL"
        int year "NULL, CHECK 1900..2100"
        varchar cover_url "NULL"
        timestamptz created_at
    }
    TASK {
        int id PK
        int textbook_id FK "NOT NULL, ON DELETE CASCADE"
        varchar task_number "NOT NULL, UNIQUE вместе с textbook_id"
        jsonb content_json "NOT NULL, CHECK есть ключ type"
        timestamptz created_at
    }
```

## Как читать

| Связь | Мощность | Участие | Как сделано в SQL |
|---|---|---|---|
| Subject → Textbook | 1 : N (у предмета много учебников) | учебник **обязан** иметь предмет; у предмета учебников может и не быть | `textbooks.subject_id INT NOT NULL REFERENCES subjects(id)` |
| Textbook → Task | 1 : N (у учебника много заданий) | задание **обязано** принадлежать учебнику; учебник может быть пустым (Геометрия) | `tasks.textbook_id INT NOT NULL REFERENCES textbooks(id)` |

* `||` — «ровно один» (обязательное участие, `NOT NULL` на FK);
* `o{` — «ноль или много» (воронья лапка = «много»).

Файл `er-diagram.drawio` открывается на <https://app.diagrams.net> (File → Open from → Device).
Там же можно сделать File → Export as → PNG, если нужна картинка для печати.
