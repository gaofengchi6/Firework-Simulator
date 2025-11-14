using System;
using System.Collections.Generic;
using ShapeLibrary;

namespace Fireworks
{
	public class ShapeExplosionPattern : IExplosionPattern
	{
		private static readonly Random _random = new Random();

		public int NumberOfParticles { get; }
		public Vector LaunchVelocity { get; }
		public Vector ExplosionVelocity { get; }  // Default magnitude

		public List<Vector> ExplosionDirections { get; }

		public ShapeExplosionPattern(IShape shape, float magnitude = 5f)
		{
			LaunchVelocity = new Vector(0, -(float)(_random.NextDouble() * 5 + 11));
			ExplosionVelocity = new Vector(0, -magnitude);
			ExplosionDirections = ConvertVerticesToDirections(shape, magnitude);

			NumberOfParticles = ExplosionDirections.Count;
		}

        private List<Vector> ConvertVerticesToDirections(IShape shape, float magnitude)
        {
            var dirs = new List<Vector>();
            float cx = 0, cy = 0;
            foreach (var v in shape.Vertices)
            {
                cx += v.X;
                cy += v.Y;
            }
            cx /= shape.Vertices.Count;
            cy /= shape.Vertices.Count;

            foreach (var v in shape.Vertices)
            {
                Vector dir = new Vector(v.X - cx, v.Y - cy);
                float length = (float)Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
                if (length > 0)
                {
                    dir *= (magnitude / length);
                }
                dir += new Vector(
                    (float)(_random.NextDouble() * 0.5 - 0.25f),
                    (float)(_random.NextDouble() * 0.5 - 0.25f)
                );
                dirs.Add(dir);
            }

            return dirs;
        }
    }
}
