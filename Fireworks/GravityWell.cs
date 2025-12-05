using ShapeLibrary;

namespace Fireworks
{
    public class GravityWell
    {
        public Vector Position { get; set; }
        public float Strength { get; set; }
        public float Radius { get; set; }
        public bool IsActive { get; set; }
        public ICircle Circle { get; private set; }

        public GravityWell()
        {
            Position = new Vector(0, 0);
            Strength = 2000f;
            Radius = 100f;
            IsActive = false;
            UpdateCircle();
        }
        public void UpdatePosition(Vector newPosition)
        {
            Position = newPosition;
            UpdateCircle();
        }
        private void UpdateCircle()
        {
            Circle = ShapesFactory.CreateCircle(
                Position.X,
                Position.Y,
                5f,
                new Colour(255, 100, 100),
                12
            );
        }
        public Vector CalculateForce(Vector particlePosition)
        {
            if (!IsActive)
                return new Vector(0, 0);
            Vector direction = new Vector(
                Position.X - particlePosition.X,
                Position.Y - particlePosition.Y
            );

            float distance = (float)System.Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
            if (distance > Radius || distance < 5f)
                return new Vector(0, 0);
            float forceMagnitude = Strength / (distance * distance);
            if (distance > 0)
            {
                direction = new Vector(
                    direction.X / distance,
                    direction.Y / distance
                );
            }
            return new Vector(
                direction.X * forceMagnitude,
                direction.Y * forceMagnitude
            );
        }
    }
}