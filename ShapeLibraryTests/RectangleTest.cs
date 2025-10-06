using ShapeLibrary;
namespace ShapeLibraryTests;

[TestClass]
public class RectangleTest
{
    [TestMethod]
    public void Constructor_ShouldAssignPropertiesCorrectly()
    {
        float x = 10, y = 20, width = 30, height = 40;
        Colour colour = new Colour(1, 1, 1);

        var rect = new Rectangle(x, y, width, height, colour);

        Assert.AreEqual(x, rect.X);
        Assert.AreEqual(y, rect.Y);
        Assert.AreEqual(width, rect.Width);
        Assert.AreEqual(height, rect.Height);
        Assert.AreEqual(colour, rect.Colour);
    }

    [TestMethod]
    public void Vertices_ShouldBeCalculatedClockwise_FromTopLeft()
    {
        Colour colour = new Colour(1, 1, 1);
        var rect = new Rectangle(0, 0, 10, 5, colour);

        List<Vector> vertices = rect.Vertices;

        Assert.AreEqual(4, vertices.Count);
        Assert.AreEqual(new Vector(0, 0), vertices[0]);
        Assert.AreEqual(new Vector(10, 0), vertices[1]);
        Assert.AreEqual(new Vector(10, 5), vertices[2]);
        Assert.AreEqual(new Vector(0, 5), vertices[3]);
    }

    [TestMethod]
    public void Vertices_ShouldBeLazyInitialized_AndCached()
    {
        Colour colour  = new Colour(1,1,1);
        // Arrange
        var rect = new Rectangle(1, 2, 3, 4, colour);

        // Act
        var v1 = rect.Vertices;
        var v2 = rect.Vertices;

        // Assert ¡ª same object reference (cached list)
        Assert.AreSame(v1, v2);
    }

    [TestMethod]
    [ExpectedException(typeof(System.ArgumentException))]
    public void Constructor_ShouldThrowException_ForInvalidWidth()
    {
        Colour colour = new Colour(1, 1, 1);
        _ = new Rectangle(0, 0, -1, 10, colour);
    }

    [TestMethod]
    [ExpectedException(typeof(System.ArgumentException))]
    public void Constructor_ShouldThrowException_ForInvalidHeight()
    {
        Colour colour = new Colour(1, 1, 1);
        _ = new Rectangle(0, 0, 10, 0, colour);
    }
}