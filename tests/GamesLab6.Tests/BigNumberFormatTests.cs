using GamesLab6.Core.Numbers;
using NUnit.Framework;

namespace GamesLab6.Tests;

[TestFixture]
public sealed class BigNumberFormatTests
{
    [TestCase("0", "0")]
    [TestCase("000", "0")]
    [TestCase(" 00019005017 ", "19005017")]
    [TestCase("1000000000", "1000000000")]
    public void ToString_ProducesCanonicalDecimalText(string input, string expected)
    {
        Assert.AreEqual(expected, new BigNumber(input).ToString());
    }
}
