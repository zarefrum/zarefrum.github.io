using GdzWeb.Models;
using Npgsql;

namespace GdzWeb.Data;

// Слой доступа к данным: все SQL-запросы приложения лежат здесь.
// ВСЕ запросы параметризованные ($1) — значения от пользователя
// никогда не склеиваются со строкой SQL, поэтому SQL-инъекция невозможна.
public class Repository
{
    private readonly NpgsqlDataSource _db;

    public Repository(NpgsqlDataSource db)
    {
        _db = db;
    }

    // Список учебников с количеством заданий.
    // LEFT JOIN — чтобы учебник без заданий тоже попал в список (с 0).
    public async Task<List<Textbook>> GetTextbooks()
    {
        var result = new List<Textbook>();
        await using var cmd = _db.CreateCommand(@"
            SELECT t.id, t.title, t.author, t.year, s.name, COUNT(tk.id) AS task_count
            FROM textbooks t
            JOIN subjects s    ON s.id = t.subject_id
            LEFT JOIN tasks tk ON tk.textbook_id = t.id
            GROUP BY t.id, s.name
            ORDER BY t.id");

        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            result.Add(new Textbook
            {
                Id          = r.GetInt32(0),
                Title       = r.GetString(1),
                Author      = r.GetString(2),
                Year        = r.IsDBNull(3) ? null : r.GetInt32(3),
                SubjectName = r.GetString(4),
                TaskCount   = (int)r.GetInt64(5)   // COUNT в PostgreSQL возвращает bigint
            });
        }
        return result;
    }

    // Один учебник по id (null, если такого нет)
    public async Task<Textbook?> GetTextbook(int id)
    {
        await using var cmd = _db.CreateCommand(@"
            SELECT t.id, t.title, t.author, t.year, s.name
            FROM textbooks t
            JOIN subjects s ON s.id = t.subject_id
            WHERE t.id = $1");
        cmd.Parameters.AddWithValue(id);

        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new Textbook
        {
            Id          = r.GetInt32(0),
            Title       = r.GetString(1),
            Author      = r.GetString(2),
            Year        = r.IsDBNull(3) ? null : r.GetInt32(3),
            SubjectName = r.GetString(4)
        };
    }

    // Список заданий учебника (без контента — он нужен только на странице задания)
    public async Task<List<TaskItem>> GetTasksByTextbook(int textbookId)
    {
        var result = new List<TaskItem>();
        await using var cmd = _db.CreateCommand(@"
            SELECT id, task_number
            FROM tasks
            WHERE textbook_id = $1
            ORDER BY id");
        cmd.Parameters.AddWithValue(textbookId);

        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            result.Add(new TaskItem
            {
                Id         = r.GetInt32(0),
                TextbookId = textbookId,
                TaskNumber = r.GetString(1)
            });
        }
        return result;
    }

    // Задание с контентом. content_json::text — получаем JSON как строку,
    // дальше разбираем её в C# через JsonDocument.Parse.
    public async Task<TaskItem?> GetTaskContent(int id)
    {
        await using var cmd = _db.CreateCommand(@"
            SELECT tk.id, tk.textbook_id, t.title, tk.task_number,
                   tk.content_json::text
            FROM tasks tk
            JOIN textbooks t ON t.id = tk.textbook_id
            WHERE tk.id = $1");
        cmd.Parameters.AddWithValue(id);

        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new TaskItem
        {
            Id            = r.GetInt32(0),
            TextbookId    = r.GetInt32(1),
            TextbookTitle = r.GetString(2),
            TaskNumber    = r.GetString(3),
            ContentJson   = r.GetString(4)
        };
    }
}
