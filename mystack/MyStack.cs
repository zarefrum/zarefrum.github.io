using System;

// Правило инкапсуляции: поля items, top и capacity закрыты (private),
// чтобы внешний код не мог нарушить инвариант стека
// (top = -1 при пустом стеке; 0 <= top < capacity).
// Доступ к состоянию - только через свойства-аксессоры и методы.
// get-аксессоры дают чтение без права изменения;
// set-аксессор с проверкой (если он нужен) контролирует корректность значения.
// Прямой доступ к массиву items снаружи класса запрещён.
//
// Стек хранит строки (string), потому что в задаче на ПСП в него кладутся
// имена HTML-тегов ("a", "div", ...).
public class MyStack
{
    private const int DefaultCapacity = 4;

    private string[] items;
    private int top;
    private int capacity;

    // get-аксессор: только чтение количества элементов, set отсутствует,
    // чтобы извне нельзя было подменить размер стека.
    public int Count
    {
        get { return top + 1; }
    }

    public int Capacity
    {
        get { return capacity; }
    }

    public MyStack()
    {
        capacity = DefaultCapacity;
        items = new string[capacity];
        top = -1;
    }

    public MyStack(int initialCapacity)
    {
        if (initialCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity),
                "Ёмкость должна быть положительной.");

        capacity = initialCapacity;
        items = new string[capacity];
        top = -1;
    }

    // Кладёт элемент на вершину; при заполнении массив увеличивается вдвое.
    public void Push(string value)
    {
        if (top + 1 == capacity)
            Grow();

        items[++top] = value;
    }

    // Показывает вершину без снятия.
    public string Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст: Peek невозможен.");

        return items[top];
    }

    // Снимает и возвращает вершину.
    public string Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст: Pop невозможен.");

        string value = items[top];
        items[top] = null; // не держим лишнюю ссылку
        top--;
        return value;
    }

    // Проверяет, есть ли элемент в стеке.
    public bool Contains(string value)
    {
        for (int i = 0; i <= top; i++)
            if (items[i] == value)
                return true;

        return false;
    }

    public bool IsEmpty()
    {
        return top == -1;
    }

    private void Grow()
    {
        capacity *= 2;
        string[] newItems = new string[capacity];

        for (int i = 0; i <= top; i++)
            newItems[i] = items[i];

        items = newItems;
    }
}
