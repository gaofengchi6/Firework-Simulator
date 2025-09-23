
using ShapeLibrary;

namespace ShapeLibraryTests;

[TestClass]
public sealed class ColourTests
{
    [TestMethod]
    public void Constructor_ValidValues_AssignProperly()
    {
        var colour = new Colour(100, 150, 200);
        Assert.AreEqual(new Colour(100, 150, 200), colour);

    }
    [TestMethod]
    public void Constructor_LessThanZero_ShouldConvertToZero()
    {
        var colour = new Colour(-100, -150, -200);
        Assert.AreEqual(new Colour(0, 0, 0), colour);
    }
    [TestMethod]
    public void Constructor_GreaterThan255_ShouldConvertTo255()
    {
        var colour = new Colour(300, 400, 500);
        Assert.AreEqual(new Colour(255, 255, 255), colour);
    }
    [TestMethod]
    public void AdditionOperator_ShouldAddColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(50, 100, 80);
        var result = colour1 + colour2;
        Assert.AreEqual(new Colour(150, 250, 280), result);
    }

    [TestMethod]
    public void SubtractionOperator_ShouldSubtractColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(50, 100, 80);
        var result = colour1 - colour2;
        Assert.AreEqual(new Colour(50, 50, 120), result);
    }

    [TestMethod]
    public void MultiplicationOperator_ShouldMultiplyColourByScalar()
    {
        var colour = new Colour(100, 150, 200);
        var result = colour * 2;
        Assert.AreEqual(new Colour(200, 300, 400), result);
    }


    [TestMethod]
    public void MutiplicationOperator_NegativeScalar_ShouldConvertToZero()
    {
        var colour = new Colour(100, 150, 200);
        var result = colour * -2;
        Assert.AreEqual(new Colour(0, 0, 0), result);
    }


    [TestMethod]
    public void EqualityOperator_ShouldReturnTrueForEqualColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(100, 150, 200);
        Assert.IsTrue(colour1 == colour2);
    }

    [TestMethod]
    public void InequalityOperator_ShouldReturnTrueForDifferentColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(50, 100, 80);
        Assert.IsTrue(colour1 != colour2);
    }
    [TestMethod]
    public void GetHashCode_ShouldReturnSameHashCodeForEqualColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(100, 150, 200);
        Assert.AreEqual(colour1.GetHashCode(), colour2.GetHashCode());
    }
    [TestMethod]
    public void GetHashCode_ShouldReturnDifferentHashCodeForDifferentColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(50, 100, 80);
        Assert.AreNotEqual(colour1.GetHashCode(), colour2.GetHashCode());
    }

    [TestMethod]
    public void Equals_ShouldReturnTrueForEqualColours()
    {
        var colour1 = new Colour(100, 150, 200);
        var colour2 = new Colour(100, 150, 200);
        Assert.IsTrue(colour1.Equals(colour2));
    }

}
