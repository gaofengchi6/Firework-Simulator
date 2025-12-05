namespace ShapeLibrary
{
    public class Star : IShape
    {
        private List<Vector>? _vertices;
        public Vector Center { get; }
        public float OuterRadius { get; }
        public float InnerRadius { get; }
        public int Points { get; }
        public Colour Colour { get; }

        public Star(float centerX, float centerY, float outerRadius, float innerRadius, Colour colour, int points = 5)
        {
            if (outerRadius <= 0) throw new ArgumentException("Outer radius must be positive");
            if (innerRadius <= 0) throw new ArgumentException("Inner radius must be positive");
            if (points < 3) throw new ArgumentException("Points must be at least 3");

            Center = new Vector(centerX, centerY);
            OuterRadius = outerRadius;
            InnerRadius = innerRadius;
            Points = points;
            Colour = colour;
        }
        public List<Vector> Vertices
        {
            get
            {
                if (_vertices == null)
                {
                    _vertices = new List<Vector>();
                    float angleStep = (float)(2 * Math.PI / (Points * 2));
                    float startAngle = -MathF.PI / 2;

                    for (int i = 0; i < Points * 2; i++)
                    {
                        float angle = startAngle + i * angleStep;
                        float radius = i % 2 == 0 ? OuterRadius : InnerRadius;
                        float x = Center.X + radius * (float)Math.Cos(angle);
                        float y = Center.Y + radius * (float)Math.Sin(angle);
                        _vertices.Add(new Vector(x, y));
                    }
                }
                return _vertices;
            }
        }
    }
}