using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TribonacciServiceTests
{
    [TestMethod]
    public void Case1()
    {
        var input = new[] { 2, 3, 4 };
        var expect = new[] { 2, 3, 4, 9, 16 };

        var result = Tribonacci.Generate(input, 5);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case2()
    {
        var input = new[] { 0, 1 };
        var expect = new[] { 0, 1, 1, 2 };

        var result = Tribonacci.Generate(input, 4);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case3()
    {
        var input = new[] { 3 };
        var expect = new[] { 3, 3, 6 };

        var result = Tribonacci.Generate(input, 3);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case4()
    {
        var input = new[] { 10, 10, 10 };
        var expect = new[] { 10, 10, 10, 30, 50 };

        var result = Tribonacci.Generate(input, 5);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case5()
    {
        var input = Array.Empty<int>();
        var expect = new[] { 0, 0, 0 };

        var result = Tribonacci.Generate(input, 3);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case6()
    {
        var input = new[] { 1, 3 };
        var expect = new[] { 1 };

        var result = Tribonacci.Generate(input, 1);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void Case7()
    {
        var input = new[] { 10 };
        var expect = new[] { 10, 10, 20, 40 };

        var result = Tribonacci.Generate(input, 4);
        CollectionAssert.AreEqual(expect, result);
    }

    [TestMethod]
    public void CaseError()
    {
        Assert.ThrowsException<ArgumentException>(() => Tribonacci.Generate(new[] { 1, 2, 3, 4 }, 5));
    }

   
}
