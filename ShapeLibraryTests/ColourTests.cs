using ShapeLibrary;

namespace ShapeLibraryTests;

[TestClass]
public class ColourTests
{
    [TestMethod]
    public void ColourConstructorTest()
    {
        Colour test = new Colour(50, 100, 150);
        Assert.AreEqual(50, test.Red);
        Assert.AreEqual(100, test.Green);
        Assert.AreEqual(150, test.Blue);
    }

    [TestMethod]
    public void ColourConstructorExceptTest()
    {
        Assert.ThrowsException<ArgumentException>(() => new Colour(-20, 30, 50));
        Assert.ThrowsException<ArgumentException>(() => new Colour(20, 30, 950));
    }

    [TestMethod]
    public void ColourAddTest()
    {
        Colour test = new Colour(50, 100, 150);
        Colour test2 = new Colour(50, 50, 50);

        Colour result = test + test2;

        Assert.AreEqual(100, result.Red);
        Assert.AreEqual(150, result.Green);
        Assert.AreEqual(200, result.Blue);
    }

    [TestMethod]
    public void ColourAddOver255Test()
    {
        Colour test = new Colour(50, 100, 150);
        Colour test2 = new Colour(50, 50, 200);

        Colour result = test + test2;

        Assert.AreEqual(255, result.Blue);
    }

    [TestMethod]
    public void ColourSubtractTest()
    {
        Colour test = new Colour(100, 150, 200);
        Colour test2 = new Colour(50, 50, 50);

        Colour result = test - test2;

        Assert.AreEqual(50, result.Red);
        Assert.AreEqual(100, result.Green);
        Assert.AreEqual(150, result.Blue);
    }

    [TestMethod]
    public void ColourSubtractUnder0Test()
    {
        Colour test = new Colour(50, 100, 150);
        Colour test2 = new Colour(50, 50, 200);

        Colour result = test - test2;

        Assert.AreEqual(0, result.Blue);
    }

    [TestMethod]
    public void ColourMultiplyExceptTest()
    {
        Assert.ThrowsException<ArgumentException>(() => new Colour(-20, 30, 50) * -1);
    }

    [TestMethod]
    public void ColourMultiplyTest()
    {
        Colour test = new Colour(10, 20, 30);;
        Colour result = test * 4;

        Assert.AreEqual(40, result.Red);
        Assert.AreEqual(80, result.Green);
        Assert.AreEqual(120, result.Blue);
    }

    [TestMethod]
    public void ColourMultiplyOver255Test()
    {
        Colour test = new Colour(50, 100, 150);
        Colour result = test * 2;

        Assert.AreEqual(255, result.Blue);
    }

    [TestMethod]
    public void ColourEqualsTest()
    {
        Colour test = new Colour(10, 20, 30);
        Colour test2 = new Colour(50, 100, 150);

        Colour test3 = new Colour(50, 100, 150);
        Colour test4 = new Colour(50, 100, 150);

        Assert.IsFalse(test == test2);
        Assert.IsTrue(test3 == test4);
    }

    [TestMethod]
    public void ColourNotEqualsTest()
    {
        Colour test = new Colour(10, 20, 30);
        Colour test2 = new Colour(50, 100, 150);

        Colour test3 = new Colour(50, 100, 150);
        Colour test4 = new Colour(50, 100, 150);

        Assert.IsFalse(test3 != test4);
        Assert.IsTrue(test != test2);
    }

    [TestMethod]
    public void ColourToStringTest()
    {
        Colour test = new Colour(50, 100, 150);
        Assert.AreEqual(test.ToString(), "Red: 50, Green: 100, Blue: 150");
    }

}
