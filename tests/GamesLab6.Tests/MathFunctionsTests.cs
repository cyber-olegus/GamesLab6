using GamesLab6.Core;
using NUnit.Framework;

namespace GamesLab6.Tests;

[TestFixture]
public sealed class MathFunctionsTests
{
    [TestCase(0, 0)]
    [TestCase(1, 2.54)]
    [TestCase(2, 5.08)]
    [TestCase(2.5, 6.35)]
    [TestCase(0.01, 0.0254)]
    [TestCase(100, 254)]
    public void InchesToCentimeters_ConvertsLength(double inches, double expected)
    {
        Assert.AreEqual(expected, MathFunctions.InchesToCentimeters(inches), 1e-10);
    }

    [TestCase(-0.25, "Длина должна быть конечным неотрицательным числом.")]
    [TestCase(double.NaN, "Длина должна быть конечным неотрицательным числом.")]
    [TestCase(double.PositiveInfinity, "Длина должна быть конечным неотрицательным числом.")]
    [TestCase(double.NegativeInfinity, "Длина должна быть конечным неотрицательным числом.")]
    [TestCase(double.MaxValue, "Длина в сантиметрах слишком велика.")]
    public void InchesToCentimeters_RejectsInvalidLength(double inches, string expectedMessage)
    {
        var exception = Assert.Throws<ArgumentException>(() => MathFunctions.InchesToCentimeters(inches));
        Assert.AreEqual(expectedMessage, exception!.Message);
    }

    [TestCase(0)]
    [TestCase(2)]
    [TestCase(-4)]
    [TestCase(int.MinValue)]
    public void IsEven_ReturnsTrueForEvenInteger(int value)
    {
        Assert.IsTrue(MathFunctions.IsEven(value));
    }

    [TestCase(1)]
    [TestCase(-3)]
    [TestCase(int.MaxValue)]
    public void IsEven_ReturnsFalseForOddInteger(int value)
    {
        Assert.IsFalse(MathFunctions.IsEven(value));
    }

    [TestCase(new int[] { 3, 9, 2 }, 9)]
    [TestCase(new int[] { -9, -2, -8 }, -2)]
    [TestCase(new int[] { -5 }, -5)]
    [TestCase(new int[] { 9, 7, 3 }, 9)]
    [TestCase(new int[] { 2, 4, 9 }, 9)]
    [TestCase(new int[] { 0, 0, -1 }, 0)]
    [TestCase(new int[] { int.MinValue, 0, int.MaxValue }, int.MaxValue)]
    public void Max_FindsLargestElement(int[] values, int expected)
    {
        Assert.AreEqual(expected, MathFunctions.Max(values));
    }

    [TestCase(null, "Массив не задан.")]
    [TestCase(new int[] { }, "Массив не должен быть пустым.")]
    public void Max_RejectsMissingElements(int[]? values, string expectedMessage)
    {
        var exception = Assert.Throws<ArgumentException>(() => MathFunctions.Max(values));
        Assert.AreEqual(expectedMessage, exception!.Message);
    }

    [TestCase(17, 5, 2)]
    [TestCase(20, 5, 0)]
    [TestCase(3, 7, 3)]
    [TestCase(7, 7, 0)]
    [TestCase(0, 5, 0)]
    [TestCase(-17, 5, -2)]
    [TestCase(int.MinValue, 3, -2)]
    [TestCase(int.MaxValue, 1, 0)]
    public void Remainder_ReturnsExpectedRemainder(int dividend, int divisor, int expected)
    {
        Assert.AreEqual(expected, MathFunctions.Remainder(dividend, divisor));
    }

    [TestCase(10, 0)]
    [TestCase(10, -2)]
    [TestCase(int.MinValue, -1)]
    public void Remainder_RejectsNonPositiveDivisor(int dividend, int divisor)
    {
        var exception = Assert.Throws<ArgumentException>(() => MathFunctions.Remainder(dividend, divisor));
        Assert.AreEqual("Делитель должен быть положительным числом.", exception!.Message);
    }
}
