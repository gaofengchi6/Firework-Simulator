namespace ShapeLibrary;
public class ShapesFactory
{
    public static ICircle CreateCircle(float centerX, float centerY, float radius, Colour colour, int numberOfPoints)
    {
        ICircle circle = new Circle(centerX, centerY, radius, colour, numberOfPoints);
        return circle;
    }

    public static IRectangle CreateRectangle(float x, float y, float width, float height, Colour colour)
    {
        IRectangle rectangle = new Rectangle(x, y, width, height, colour);
        return rectangle;
    }
    public static IShape CreateStar(float centerX, float centerY, float outerRadius, float innerRadius, Colour colour, int points = 5)
    {
        return new Star(centerX, centerY, outerRadius, innerRadius, colour, points);
    }
}