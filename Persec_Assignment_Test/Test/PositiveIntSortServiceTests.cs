using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class PositiveIntSortServiceTests
{
    [TestMethod]
    public void SortValid()
    {
        var result = PositiveIntSort.SortDigits("3008");
        Assert.AreEqual("8300", result);

        var result2 = PositiveIntSort.SortDigits("1989");
        Assert.AreEqual("9981", result2);

        var result3 = PositiveIntSort.SortDigits("2679");
        Assert.AreEqual("9762", result3);

        var result4 = PositiveIntSort.SortDigits("9163");
        Assert.AreEqual("9631", result4);
    }
}
