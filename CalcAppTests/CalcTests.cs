using ConsoleCalcApp;

namespace CalcAppTests;

[TestClass]
public sealed class CalcTests
{
    [TestMethod]
    public void HPozLPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(8, 2), 4);
    }

    [TestMethod]
    public void LPozHPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(2, 8), 4);
    }

    [TestMethod]
    public void ZPHPozRetCorr()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => CalcApp.Divide(0, 8));
    }
    
    [TestMethod]
    public void HpozZPozRetCorr()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => CalcApp.Divide(4, 0));
    }
    
    [TestMethod]
    public void HPozHPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(3, 3), 1);
    }

    [TestMethod]
    public void HNegLPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(-1, 0), 0);
    }

    [TestMethod]
    public void ZNegHPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(0, -1), 0);
    }

    [TestMethod]
    public void HNegHNegRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(-1, -1), 1);
    }

    [TestMethod]
    public void ZeroZeroRetCorr()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => CalcApp.Divide(0, 0));
    }

    [TestMethod]
    public void HNegHNegRetCorr2()
    {
        Assert.AreEqual(CalcApp.Divide(-2, -8), 0.25);
    }

    [TestMethod]
    public void HNegHNegRetCorr3()
    {
        Assert.AreEqual(CalcApp.Divide(-8, -2), 0.25);
    }

    [TestMethod]
    public void HPozHNegRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(5, -2), -2.5);
    }

    [TestMethod]
    public void HNegHPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(-2, 5), -2.5);
    }

    [TestMethod]
    public void HPozHPozRetCorr2()
    {
        Assert.AreEqual(CalcApp.Divide(2, 5), 2.5);
    }

    [TestMethod]
    public void HPozHPozRetCorr3()
    {
        Assert.AreEqual(CalcApp.Divide(5, 2), 2.5);
    }

    [TestMethod]
    public void MultipleParamsRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(2.5, 5), 2);
    }

    [TestMethod]
    public void HPozMultipleParamsRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(0.5, 2), 4);
    }

    [TestMethod]
    public void HNegMultipleParamsRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(-0.5, 2), -4);
    }

    [TestMethod]
    public void HPozRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(10, 0.5), 20);
    }

    [TestMethod]
    public void HNegRetCorr()
    {
        Assert.AreEqual(CalcApp.Divide(-3, 6), -2);
    }
}