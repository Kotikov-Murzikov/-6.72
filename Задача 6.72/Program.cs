
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите f: ");
        int f = int.Parse(Console.ReadLine());
        Console.Write("Введите s: ");
        int s = int.Parse(Console.ReadLine());

        bool i = (n >= f) && ((n - f) % s == 0);
        Console.WriteLine($"{i}");
    }
}