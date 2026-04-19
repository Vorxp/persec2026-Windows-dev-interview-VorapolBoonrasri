using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TribonacciServiceTests
{
    [TestMethod]
    public void Run_WhenUserTypesExit_ReturnsToMenu()
    {
        ConsoleTestHelper.RunWithInput("Exit" + Environment.NewLine, () => Tribonacci.Run());
    }
}
