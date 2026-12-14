using System;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // dotnet run -- --test : прогон примеров из методички
        if (args.Length > 0 && args[0] == "--test")
        {
            Environment.Exit(RunTests() ? 0 : 1);
            return;
        }

        Console.WriteLine("Выберите задачу:");
        Console.WriteLine("1 - задача 7.4: только круглые скобки ( )");
        Console.WriteLine("2 - задача 7.5: скобки двух типов ( ) и [ ]");
        Console.Write("Номер: ");
        string choice = Console.ReadLine();

        Console.Write("Введите скобочную последовательность: ");
        string s = Console.ReadLine();

        if (string.IsNullOrEmpty(s))
        {
            Console.WriteLine("Пустой ввод.");
            return;
        }

        s = s.Trim();
        bool ok;

        if (choice != null && choice.Trim() == "2")
            ok = ValidTwoTypes(s);
        else
            ok = ValidRound(s);

        Console.WriteLine(ok ? "YES" : "NO");
    }

    // Задача 7.4. Только круглые скобки.
    // Вместо счётчика balance используем стек:
    //  '(' - кладём в стек (Push);
    //  ')' - если стек пуст, то закрывать нечего -> NO,
    //        иначе снимаем парную '(' со стека (Pop).
    // В конце строка правильная, только если стек пуст
    // (не осталось незакрытых открывающих скобок).
    public static bool ValidRound(string s)
    {
        MyStack stack = new MyStack();

        foreach (char c in s)
        {
            if (c == '(')
            {
                stack.Push(c);
            }
            else if (c == ')')
            {
                if (stack.IsEmpty())
                    return false;

                stack.Pop();
            }
        }

        return stack.IsEmpty();
    }

    // Задача 7.5. Скобки двух типов: ( ) и [ ].
    //  Открывающая скобка - кладём в стек.
    //  Закрывающая скобка - на вершине стека должна лежать
    //  открывающая скобка того же типа:
    //   - стек пуст -> NO;
    //   - на вершине скобка другого типа -> NO;
    //   - иначе снимаем её (Pop).
    // В конце стек должен быть пуст.
    public static bool ValidTwoTypes(string s)
    {
        MyStack stack = new MyStack();

        foreach (char c in s)
        {
            if (c == '(' || c == '[')
            {
                stack.Push(c);
                continue;
            }

            if (c != ')' && c != ']')
                continue; // пробелы и прочие символы пропускаем

            if (stack.IsEmpty())
                return false;

            char need = (c == ')') ? '(' : '[';

            if (stack.Pop() != need)
                return false;
        }

        return stack.IsEmpty();
    }

    // Примеры из методички
    private static bool RunTests()
    {
        bool allOk = true;

        Console.WriteLine("Задача 7.4:");
        allOk &= Check("(()())()", ValidRound("(()())()"), true);
        allOk &= Check(")(", ValidRound(")("), false);
        allOk &= Check("(()", ValidRound("(()"), false);

        Console.WriteLine("Задача 7.5:");
        allOk &= Check("([]())[([])]", ValidTwoTypes("([]())[([])]"), true);
        allOk &= Check("(]", ValidTwoTypes("(]"), false);
        allOk &= Check("[](", ValidTwoTypes("[]("), false);

        // длинная строка (10^5 символов) - проверка, что стек растёт
        string big = new string('(', 50000) + new string(')', 50000);
        allOk &= Check("(...) x 10^5", ValidRound(big), true);

        Console.WriteLine(allOk ? "Все тесты пройдены." : "Есть упавшие тесты.");
        return allOk;
    }

    private static bool Check(string input, bool actual, bool expected)
    {
        bool ok = actual == expected;
        Console.WriteLine($"  {(ok ? "OK  " : "FAIL")} {input,-14} -> {(actual ? "YES" : "NO")}");
        return ok;
    }
}
