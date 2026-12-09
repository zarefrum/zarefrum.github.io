using System;
using System.Text;
using System.Text.RegularExpressions;

public class Program
{
    public const string OrderError = "обнаружена ошибка порядка тегов";

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // dotnet run -- --test : прогон контрольных тестов из методички
        if (args.Length > 0 && args[0] == "--test")
        {
            Environment.Exit(RunTests() ? 0 : 1);
            return;
        }

        Console.WriteLine("Введите строку из двух HTML-тегов с одной ошибкой:");
        Console.WriteLine("пример: <a></b>");

        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Пустой ввод. Завершение.");
            return;
        }

        string fixedHtml = Fix(input.Trim());

        Console.WriteLine();
        Console.WriteLine("Исходная строка:  " + input.Trim());
        Console.WriteLine("Исправленная:     " + fixedHtml);
        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }

    // Алгоритм (раздел 4.3 методички):
    // 1. Извлекаем из строки все теги (<tag> и </tag>).
    // 2. Просматриваем их слева направо с помощью MyStack.
    // 3. Открывающий тег - Push.
    // 4. Закрывающий тег: если вершина (Peek) совпадает - Pop;
    //    иначе фиксируем ошибку и заменяем закрывающий тег на имя вершины.
    //    Если стек пуст - закрывать нечего: ошибка порядка тегов.
    // 5. Если после прохода стек не пуст (!IsEmpty()) - закрываем висящие
    //    открывающие теги (в обратном порядке, как они лежат в стеке).
    public static string Fix(string input)
    {
        MatchCollection tags = Regex.Matches(input, @"</?[a-zA-Z][a-zA-Z0-9]*>");
        MyStack stack = new MyStack();
        StringBuilder result = new StringBuilder();
        int last = 0; // позиция в input, до которой текст уже скопирован

        foreach (Match m in tags)
        {
            string tag = m.Value;

            // копируем всё, что стоит между тегами, без изменений
            result.Append(input, last, m.Index - last);
            last = m.Index + m.Length;

            if (!tag.StartsWith("</"))
            {
                stack.Push(ExtractName(tag));
                result.Append(tag);
                continue;
            }

            string closing = ExtractName(tag);

            if (stack.IsEmpty())
            {
                // закрывающий тег раньше открывающего, например </a><a>
                return OrderError;
            }

            if (stack.Peek() == closing)
            {
                stack.Pop();
                result.Append(tag);
            }
            else
            {
                // ошибка: закрывающий тег не совпал с вершиной - меняем его
                string correct = stack.Pop();
                result.Append("</" + correct + ">");
            }
        }

        result.Append(input, last, input.Length - last);

        // закрываем все висящие открывающие теги: <p><b> -> <p><b></b></p>
        while (!stack.IsEmpty())
            result.Append("</" + stack.Pop() + ">");

        return result.ToString();
    }

    private static string ExtractName(string tag)
        => tag.Trim('<', '>', '/');

    // Контрольные тесты из методички
    private static bool RunTests()
    {
        string[,] tests =
        {
            { "<a></b>",      "<a></a>" },
            { "<div></span>", "<div></div>" },
            { "<p><b>",       "<p><b></b></p>" },
            { "</a><a>",      OrderError },
        };

        bool allOk = true;

        for (int i = 0; i < tests.GetLength(0); i++)
        {
            string input = tests[i, 0];
            string expected = tests[i, 1];
            string actual = Fix(input);
            bool ok = actual == expected;
            allOk &= ok;

            Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {input,-14} -> {actual}" +
                              (ok ? "" : $"   (ожидалось: {expected})"));
        }

        Console.WriteLine(allOk ? "Все тесты пройдены." : "Есть упавшие тесты.");
        return allOk;
    }
}
