using GamesLab6.Core.Numbers;
using NUnit.Framework;

namespace GamesLab6.Tests;

[TestFixture]
public sealed class BigNumberArithmeticTests
{
    [TestCase("3712117", "15512900", "19225017")]
    [TestCase("1000000000", "999999999", "1999999999")]
    [TestCase("999999999", "1", "1000000000")]
    [TestCase("999999999999999999999999", "1", "1000000000000000000000000")]
    [TestCase("19005017", "0", "19005017")]
    [TestCase("0", "0", "0")]
    [TestCase("1", "999", "1000")]
    public void Add_ProducesExpectedDecimalText(string left, string right, string expected)
    {
        BigNumber result = new BigNumber(left) + new BigNumber(right);
        Assert.AreEqual(expected, result.ToString());
    }

    [TestCase("3712117", "1911900", "1800217")]
    [TestCase("1000000000", "1", "999999999")]
    [TestCase("1000000000", "999999999", "1")]
    [TestCase("19005017", "19005017", "0")]
    [TestCase("19005017", "0", "19005017")]
    [TestCase("1001000", "1", "1000999")]
    public void Subtract_ProducesExpectedDecimalText(string left, string right, string expected)
    {
        BigNumber result = new BigNumber(left) - new BigNumber(right);
        Assert.AreEqual(expected, result.ToString());
    }

    [TestCase("7135654", 23, "164120042")]
    [TestCase("999999", 999, "998999001")]
    [TestCase("999999999999999999", 1000, "999999999999999999000")]
    [TestCase("19005017", 1, "19005017")]
    [TestCase("7135654", 0, "0")]
    [TestCase("0", 23, "0")]
    [TestCase("5", 1.5, "7")]
    [TestCase("15000000", 1e-7, "1")]
    public void Multiply_ProducesExpectedDecimalText(string value, double multiplier, string expected)
    {
        BigNumber result = new BigNumber(value) * multiplier;
        Assert.AreEqual(expected, result.ToString());
    }

    [TestCase("10014217", 3, "3338072")]
    [TestCase("10", 3, "3")]
    [TestCase("2", 3, "0")]
    [TestCase("3", 3, "1")]
    [TestCase("0", 3, "0")]
    [TestCase("19005017", 1, "19005017")]
    [TestCase("1000000000000000000000", 1000, "1000000000000000000")]
    [TestCase("7", 0.5, "14")]
    [TestCase("5", 1.5, "3")]
    public void Divide_ProducesExpectedIntegerQuotient(string value, double divisor, string expected)
    {
        BigNumber result = new BigNumber(value) / divisor;
        Assert.AreEqual(expected, result.ToString());
    }
}
