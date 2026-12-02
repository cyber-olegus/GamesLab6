using System.Globalization;
using System.Text;
using GamesLab6.Core;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Лабораторная работа №6. Модульное тестирование");

while (true)
{
    Console.WriteLine("\n1 — Дюймы в сантиметры");
    Console.WriteLine("2 — Проверить чётность");
    Console.WriteLine("3 — Максимум массива");
    Console.WriteLine("4 — Остаток от деления");
    Console.WriteLine("0 — Выход");
    Console.Write("Выбери действие: ");

    string? option = Console.ReadLine()?.Trim();
    if (option is null or "0")
        return;

    try
    {
        switch (option)
        {
            case "1":
                string length = ReadLine("Длина в дюймах: ").Replace(',', '.');
                if (!double.TryParse(length, NumberStyles.Float, CultureInfo.InvariantCulture, out double inches))
                    throw new ArgumentException("Введи число. Дробную часть можно отделить точкой или запятой.");

                Console.WriteLine($"Результат: {MathFunctions.InchesToCentimeters(inches)} см");
                break;
            case "2":
                int value = ParseInteger(ReadLine("Целое число: "));
                Console.WriteLine(MathFunctions.IsEven(value) ? "Число чётное." : "Число нечётное.");
                break;
            case "3":
                string[] parts = ReadLine("Целые числа через пробел: ")
                    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                int[] values = Array.ConvertAll(parts, ParseInteger);
                Console.WriteLine($"Максимум: {MathFunctions.Max(values)}");
                break;
            case "4":
                int dividend = ParseInteger(ReadLine("Делимое: "));
                int divisor = ParseInteger(ReadLine("Положительный делитель: "));
                Console.WriteLine($"Остаток: {MathFunctions.Remainder(dividend, divisor)}");
                break;
            default:
                Console.WriteLine("Выбери пункт от 0 до 4.");
                break;
        }
    }
    catch (EndOfStreamException)
    {
        return;
    }
    catch (ArgumentException error)
    {
        Console.WriteLine($"Ошибка: {error.Message}");
    }
}

static string ReadLine(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? throw new EndOfStreamException();
}

static int ParseInteger(string input)
{
    if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        return value;

    throw new ArgumentException("Введи целое число от −2147483648 до 2147483647.");
}
