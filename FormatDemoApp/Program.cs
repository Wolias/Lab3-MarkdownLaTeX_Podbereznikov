using System;

class FormatDemo
{
    static void Main()
    {
        // **Жирный**: запрос первого числа
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine());

        // *Курсив*: запрос второго числа
        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine());

        // `код`: вычисление суммы
        double sum = a + b;

        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine("***Готово!***");
    }
}
