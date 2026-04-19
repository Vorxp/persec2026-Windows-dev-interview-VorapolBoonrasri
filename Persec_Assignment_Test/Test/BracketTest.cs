using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class BracketValidatorTests
{
    [TestMethod]
    public void IsPass()
    {
        Assert.IsTrue(BracketValidator.IsValid("()"));
        Assert.IsTrue(BracketValidator.IsValid("({})"));
        Assert.IsTrue(BracketValidator.IsValid("({[]})"));
        Assert.IsTrue(BracketValidator.IsValid("({{()}})"));
        Assert.IsTrue(BracketValidator.IsValid("[]"));
        Assert.IsTrue(BracketValidator.IsValid("{[]}"));
        Assert.IsTrue(BracketValidator.IsValid("{({})}"));
    }                                                   

    [TestMethod]
    public void IsFail()
    {
        Assert.IsFalse(BracketValidator.IsValid("()"));
        Assert.IsFalse(BracketValidator.IsValid("({})"));
        Assert.IsFalse(BracketValidator.IsValid("({[]})"));
        Assert.IsFalse(BracketValidator.IsValid("({{()}})"));
        Assert.IsFalse(BracketValidator.IsValid("[]"));
        Assert.IsFalse(BracketValidator.IsValid("{[]}"));
        Assert.IsFalse(BracketValidator.IsValid("{({})}"));
    }
}