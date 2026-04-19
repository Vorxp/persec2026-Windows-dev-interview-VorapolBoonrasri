using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class RomanNumeralServiceTests
{
    [TestMethod]
    public void ConvertToRomanTest()
    {
        var result = RomanNumeral.ConvertToRoman(1989);
        Assert.AreEqual("MCMLXXXIX", result);

        var result2 = RomanNumeral.ConvertToRoman(2000);
        Assert.AreEqual("MM", result2);

        var result3 = RomanNumeral.ConvertToRoman(68);
        Assert.AreEqual("LXVIII", result3);

        var result4 = RomanNumeral.ConvertToRoman(109);
        Assert.AreEqual("CIX", result4);
    }

    [TestMethod]
    public void ConvertToIntTest()
    {
        var result = RomanNumeral.ConvertToInt("MCMLXXXIX");
        Assert.AreEqual(1989, result);

        var result2 = RomanNumeral.ConvertToInt("MM");
        Assert.AreEqual(2000, result2);

        var result3 = RomanNumeral.ConvertToInt("LXVIII");
        Assert.AreEqual(68, result3);

        var result4 = RomanNumeral.ConvertToInt("CIX");
        Assert.AreEqual(109, result4);
    }
}
