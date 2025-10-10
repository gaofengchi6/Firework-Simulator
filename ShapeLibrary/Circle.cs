using System;
using System.Collections.Generic;

namespace ShapeLibrary;
internal class Circle : ICircle
{
    private List<Vector>? _vertices;
    public int NumberOfPoints { get; }
    public Vector Center{ get; }
    public Colour Colour{ get; }
    public float Radius { get; }
    public Circle(float centerX, float centerY, float radius, Colour colour, int numberOfPoints)
    {
        if (radius < 0)
        {
            throw new ArgumentException("Radius must be positive", nameof(radius));
        }

        if (numberOfPoints < 3)
        {
            throw new ArgumentException("NumberOfPoints must be greater than 2", nameof(numberOfPoints));
        }
        Center = new Vector(centerX, centerY);
        Colour = colour;
        Radius = radius;
        NumberOfPoints = numberOfPoints;
    }

    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                _vertices = new List<Vector>(NumberOfPoints);
                float angleStep = (float)(2 * Math.PI / NumberOfPoints);
                for (int i = 0; i < NumberOfPoints; i++)
                {
                    float q = i * angleStep;
                    float x = Center.X + Radius * (float)Math.Cos(q);
                    float y = Center.Y + Radius * (float)Math.Sin(q);
                    _vertices.Add(new Vector(x, y));
                }
            }
            return _vertices;
        }
    }


}