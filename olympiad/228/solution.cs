using System;

class Program
{
    static void Main()
    {
        // числа могут быть на одной строке или на разных
        string[] p = Console.In.ReadToEnd()
            .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        long n = long.Parse(p[0]);
        long x = long.Parse(p[1]);
        long y = long.Parse(p[2]);

        if (n == 1)
        {
            Console.WriteLine(Math.Min(x, y));
            return;
        }

        // первая копия — на быстром ксероксе, дальше оба работают параллельно
        long lo = 0, hi = (n - 1) * Math.Max(x, y);
        while (lo < hi)
        {
            long mid = (lo + hi) / 2;
            if (mid / x + mid / y >= n - 1) hi = mid;
            else lo = mid + 1;
        }
        Console.WriteLine(lo + Math.Min(x, y));
    }
}
