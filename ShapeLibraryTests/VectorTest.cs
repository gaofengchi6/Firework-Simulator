using ShapeLibrary;

namespace ShapeLibraryTests;

[TestClass]
public class VectorTests
{
    [TestMethod]
    public void Constructor_ValidValues_AssignProperly()
    {
        var vector = new Vector(1.0f, -1.0f);
        Assert.AreEqual(new Vector(1f, -1.0f), vector);
    }
    [TestMethod]
    public void CopyConstructor_ShouldCreateIdenticalVector()
    {
        var original = new Vector(1.0f, 2.0f);
        var copy = new Vector(original);
        Assert.AreEqual(original, copy);
    }
    [TestMethod]
    public void AdditionOperator_ShouldAddVectors()
    {
        var vector1 = new Vector(1.0f, 2.0f);
        var vector2 = new Vector(3.0f, 4.0f);
        var result = vector1 + vector2;
        Assert.AreEqual(new Vector(4.0f, 6.0f), result);
    }

    [TestMethod]
    public void SubtractionOperator_ShouldSubtractVectors()
    {
        var vector1 = new Vector(5.0f, 7.0f);
        var vector2 = new Vector(2.0f, 3.0f);
        var result = vector1 - vector2;
        Assert.AreEqual(new Vector(3.0f, 4.0f), result);
    }

    [TestMethod]
    public void MultiplicationOperator_VectorByScalar_ShouldMultiply()
    {
        var vector = new Vector(2.0f, 3.0f);
        var result = vector * 2.0f;
        Assert.AreEqual(new Vector(4.0f, 6.0f), result);
    }

    [TestMethod]
    public void MultiplicationOperator_ScalarByVector_ShouldMultiply()
    {
        var vector = new Vector(2.0f, 3.0f);
        var result = 2.0f * vector;
        Assert.AreEqual(new Vector(4.0f, 6.0f), result);
    }
    [TestMethod]
    public void DivisionOperator_ShouldDivideVectorByScalar()
    {
        var vector = new Vector(4.0f, 6.0f);
        var result = vector / 2.0f;
        Assert.AreEqual(new Vector(2.0f, 3.0f), result);
    }

    [TestMethod]
    [ExpectedException(typeof(DivideByZeroException))]
    public void DivisionOperator_DivideByZero_ShouldThrow()
    {
        var vector = new Vector(4.0f, 6.0f);
        var result = vector / 0.0f;
    }

    [TestMethod]
    public void Magnitude_ShouldReturnCorrectValue()
    {
        var vector = new Vector(3.0f, 4.0f);
        var magnitude = vector.Magnitude();
        Assert.AreEqual(5.0f, magnitude);
     }

    [TestMethod]
    public void Normalize_ShouldReturnUnitVector()
    {
        var vector = new Vector(3.0f, 4.0f);
        var normalized = vector.Normalize();
        Assert.AreEqual(new Vector(0.6f, 0.8f), normalized);
    }

}