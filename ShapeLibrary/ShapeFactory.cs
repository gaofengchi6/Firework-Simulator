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

        
}