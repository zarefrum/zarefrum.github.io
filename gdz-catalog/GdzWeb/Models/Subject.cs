namespace GdzWeb.Models;

// Предмет (таблица subjects).
// На страницах предмет выводится через JOIN — поле Textbook.SubjectName.
public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
