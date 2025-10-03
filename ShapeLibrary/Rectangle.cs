using System;
using System.Collections.Generic;
using ShapeLibrary;
using ShapeLib;

namespace ShapeLib
{
    public class Rectangle : IRectangle
    {
        private List<Vector>? _vertices;

        public float X { get; }
        public float Y { get; }
        public float Width { get; }
        public float Height { get; }
        public Colour Colour { get; }

        public Rectangle(float x, float y, float width, float height, Colour colour)
        {
            if (width <= 0) throw new ArgumentException("Width must be positive", nameof(width));
            if (height <= 0) throw new ArgumentException("Height must be positive", nameof(height));

            X = x;
            Y = y;
            Width = width;
            Height = height;
            Colour = colour;
        }

        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>(4)
                    {
                        new Vector(X, Y),                       // Top-left
                        new Vector(X + Width, Y),               // Top-right
                        new Vector(X + Width, Y + Height),      // Bottom-right
                        new Vector(X, Y + Height)               // Bottom-left
                    };
                }
                return _vertices;
            }
        }
    }
}
