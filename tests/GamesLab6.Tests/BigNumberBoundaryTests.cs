using GamesLab6.Core.Numbers;
using NUnit.Framework;

namespace GamesLab6.Tests;

[TestFixture]
public sealed class BigNumberBoundaryTests
{
    [TestCase("0", "1")]
    [TestCase("999999999", "1000000000")]
    [TestCase("1002", "1003")]
    public void Subtract_RejectsNegativeResult(string left, string right)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = new BigNumber(left) - new BigNumber(right);
        });
        Assert.That(exception!.Message, Does.StartWith("Результат не может быть отрицательным."));
        Assert.AreEqual("other", exception.ParamName);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Divide_RejectsZeroWithEitherSign(bool negativeSign)
    {
        double zero = negativeSign ? Math.CopySign(0.0, -1.0) : 0.0;
        var exception = Assert.Throws<DivideByZeroException>(() =>
        {
            _ = new BigNumber("10014217") / zero;
        });
        Assert.AreEqual(new DivideByZeroException().Message, exception!.Message);
    }

    [TestCase("7135654")]
    public void Multiply_ByNegativeZeroReturnsZero(string value)
    {
        double negativeZero = Math.CopySign(0.0, -1.0);
        BigNumber result = new BigNumber(value) * negativeZero;
        Assert.AreEqual("0", result.ToString());
    }

    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void Multiply_RejectsInvalidCoefficient(double multiplier)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = new BigNumber(10) * multiplier;
        });
        Assert.AreEqual(new ArgumentOutOfRangeException("value").Message, exception!.Message);
    }

    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void Divide_RejectsInvalidCoefficient(double divisor)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = new BigNumber(10) / divisor;
        });
        Assert.AreEqual(new ArgumentOutOfRangeException("value").Message, exception!.Message);
    }

    [TestCase("1000000000", "999999999")]
    public void Arithmetic_LeavesOperandsUnchanged(string left, string right)
    {
        var first = new BigNumber(left);
        var second = new BigNumber(right);

        _ = first + second;
        _ = first - second;
        _ = first * 23;
        _ = first / 3;

        Assert.Multiple(() =>
        {
            Assert.AreEqual(left, first.ToString());
            Assert.AreEqual(right, second.ToString());
        });
    }
}
