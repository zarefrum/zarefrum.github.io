using System;

// Свой класс стека на массиве.
// Инкапсуляция: поля items, top и capacity закрыты (private),
// чтобы снаружи нельзя было сломать стек (top = -1, когда стек пуст).
// Работать со стеком можно только через методы Push, Pop, Peek, IsEmpty.
//
// Стек хранит символы (char), потому что в задачах на скобки
// в него кладутся открывающие скобки '(' и '['.
public class MyStack
{
    private const int DefaultCapacity = 4;

    private char[] items;   // элементы стека
    private int top;        // индекс вершины, -1 - стек пуст
    private int capacity;   // текущий размер массива

    public MyStack()
    {
        capacity = DefaultCapacity;
        items = new char[capacity];
        top = -1;
    }

    // Количество элементов (только чтение)
    public int Count
    {
        get { return top + 1; }
    }

    // Положить элемент на вершину.
    // Если массив заполнен - увеличиваем его вдвое (строка может быть до 10^5 символов).
    public void Push(char value)
    {
        if (top + 1 == capacity)
            Grow();

        top++;
        items[top] = value;
    }

    // Посмотреть вершину, не снимая её
    public char Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст: Peek невозможен.");

        return items[top];
    }

    // Снять вершину и вернуть её
    public char Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст: Pop невозможен.");

        char value = items[top];
        top--;
        return value;
    }

    public bool IsEmpty()
    {
        return top == -1;
    }

    // Увеличение массива в 2 раза с копированием элементов
    private void Grow()
    {
        capacity *= 2;
        char[] newItems = new char[capacity];

        for (int i = 0; i <= top; i++)
            newItems[i] = items[i];

        items = newItems;
    }
}
