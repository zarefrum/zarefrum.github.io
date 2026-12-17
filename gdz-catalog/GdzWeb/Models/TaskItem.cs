namespace GdzWeb.Models;

// Задание (таблица tasks).
// Называется TaskItem, а не Task, чтобы не путать с System.Threading.Tasks.Task.
public class TaskItem
{
    public int Id { get; set; }
    public int TextbookId { get; set; }
    public string TextbookTitle { get; set; } = "";
    public string TaskNumber { get; set; } = "";
    public string ContentJson { get; set; } = "";  // content_json::text — JSON строкой
}
