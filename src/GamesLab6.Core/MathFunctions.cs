namespace GamesLab6.Core;

public static class MathFunctions
{
    public static double InchesToCentimeters(double inches)
    {
        if (!double.IsFinite(inches) || inches < 0)
            throw new ArgumentException("Длина должна быть конечным неотрицательным числом.");

        double centimeters = inches * 2.54;
        if (!double.IsFinite(centimeters))
            throw new ArgumentException("Длина в сантиметрах слишком велика.");

        return centimeters;
    }

    public static bool IsEven(int value) => value % 2 == 0;

    public static int Max(int[]? values)
    {
        if (values is null)
            throw new ArgumentException("Массив не задан.");
        if (values.Length == 0)
            throw new ArgumentException("Массив не должен быть пустым.");

        // Начинаем с элемента массива, чтобы не получить 0 для отрицательных чисел.
        int maximum = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > maximum)
                maximum = values[i];
        }

        return maximum;
    }

    public static int Remainder(int dividend, int divisor)
    {
        if (divisor <= 0)
            throw new ArgumentException("Делитель должен быть положительным числом.");

        return dividend % divisor;
    }
}
