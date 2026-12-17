namespace GdzWeb.Models;

// Учебник (таблица textbooks) + пара полей из JOIN для удобного вывода
public class Textbook
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int? Year { get; set; }            // в БД year может быть NULL → int?
    public string SubjectName { get; set; } = "";
    public int TaskCount { get; set; }        // результат COUNT(...)
}
