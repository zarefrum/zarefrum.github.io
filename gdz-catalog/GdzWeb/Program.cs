using System.Net;
using System.Text;
using System.Text.Json;
using GdzWeb.Data;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Строка подключения берётся из appsettings.json, а не зашита в код (раздел 9.3).
var connString = builder.Configuration.GetConnectionString("Gdz")
    ?? throw new Exception("Не найдена строка подключения 'Gdz' в appsettings.json");

var dataSource = NpgsqlDataSource.Create(connString);
var repo = new Repository(dataSource);

var app = builder.Build();
app.UseStaticFiles();   // раздаёт файлы из wwwroot/: картинки заданий и style.css


// ===================================================================
// Уровень 1. Главная: список учебников
// GET /
// ===================================================================
app.MapGet("/", async () =>
{
    var textbooks = await repo.GetTextbooks();

    var sb = new StringBuilder();
    sb.Append("<h1>Учебники</h1>");

    if (textbooks.Count == 0)
    {
        sb.Append("<p class='empty'>Учебников пока нет.</p>");
    }
    else
    {
        sb.Append("<ul class='list'>");
        foreach (var t in textbooks)
        {
            sb.Append($"<li><a href='/textbooks/{t.Id}'>{Enc(t.Title)}</a>");
            sb.Append($"<span class='meta'>{Enc(t.Author)}{(t.Year != null ? ", " + t.Year : "")}");
            sb.Append($" · {Enc(t.SubjectName)} · заданий: {t.TaskCount}</span></li>");
        }
        sb.Append("</ul>");
    }

    return Page("Учебники", sb.ToString());
});


// ===================================================================
// Уровень 2. Страница учебника: список номеров заданий
// GET /textbooks/1
// ===================================================================
app.MapGet("/textbooks/{id:int}", async (int id) =>
{
    var textbook = await repo.GetTextbook(id);
    if (textbook == null)
        return Page("Не найдено", "<h1>Учебник не найден</h1><p><a href='/'>← На главную</a></p>", 404);

    var tasks = await repo.GetTasksByTextbook(id);

    var sb = new StringBuilder();
    sb.Append("<p class='crumbs'><a href='/'>Учебники</a> /</p>");
    sb.Append($"<h1>{Enc(textbook.Title)}</h1>");
    sb.Append($"<p class='meta'>{Enc(textbook.Author)}{(textbook.Year != null ? ", " + textbook.Year : "")} · {Enc(textbook.SubjectName)}</p>");

    if (tasks.Count == 0)
    {
        sb.Append("<p class='empty'>В этом учебнике пока нет заданий.</p>");
    }
    else
    {
        sb.Append("<ul class='tasks'>");
        foreach (var t in tasks)
        {
            sb.Append($"<li><a href='/tasks/{t.Id}'>№{Enc(t.TaskNumber)}</a></li>");
        }
        sb.Append("</ul>");
    }

    return Page(textbook.Title, sb.ToString());
});


// ===================================================================
// Уровень 3. Страница задания: контент из JSONB (картинка или HTML)
// GET /tasks/1
// ===================================================================
app.MapGet("/tasks/{id:int}", async (int id) =>
{
    var task = await repo.GetTaskContent(id);
    if (task == null)
        return Page("Не найдено", "<h1>Задание не найдено</h1><p><a href='/'>← На главную</a></p>", 404);

    var sb = new StringBuilder();
    sb.Append($"<p class='crumbs'><a href='/'>Учебники</a> / <a href='/textbooks/{task.TextbookId}'>{Enc(task.TextbookTitle)}</a> /</p>");
    sb.Append($"<h1>Задание №{Enc(task.TaskNumber)}</h1>");
    sb.Append("<div class='content'>");
    sb.Append(RenderContent(task.ContentJson));
    sb.Append("</div>");

    return Page($"№{task.TaskNumber} — {task.TextbookTitle}", sb.ToString());
});

app.Run();


// ===================================================================
// Вспомогательные функции
// ===================================================================

// Превращает content_json в HTML в зависимости от поля "type".
static string RenderContent(string json)
{
    try
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var type = root.GetProperty("type").GetString();

        if (type == "image")
        {
            var url = root.GetProperty("image_url").GetString();
            var alt = root.TryGetProperty("alt", out var a) ? a.GetString() : "";
            return $"<img src='{Enc(url)}' alt='{Enc(alt)}'>";
        }
        if (type == "html")
        {
            // HTML выводим как есть: он лежит в НАШЕЙ базе и пишется только нами.
            // Если бы контент могли присылать пользователи — нужен был бы санитайзер
            // (например, библиотека HtmlSanitizer), иначе XSS.
            return root.GetProperty("html").GetString() ?? "";
        }
        return "<p>Неизвестный тип контента</p>";
    }
    catch (Exception)
    {
        // JSON без нужных полей — не роняем страницу, а показываем сообщение
        return "<p>Контент задания повреждён</p>";
    }
}

// Экранирование < > & ' " — защита от XSS для всего, что выводим из БД.
static string Enc(string? s) => WebUtility.HtmlEncode(s ?? "");

// Общий каркас HTML-страницы.
static IResult Page(string title, string body, int status = 200)
{
    var html = $@"<!DOCTYPE html>
<html lang='ru'>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1'>
<title>{Enc(title)}</title>
<link rel='stylesheet' href='/style.css'>
</head>
<body>
<header><a href='/'>📚 Каталог учебных материалов</a></header>
<main>{body}</main>
</body>
</html>";
    return Results.Content(html, "text/html; charset=utf-8", Encoding.UTF8, status);
}
