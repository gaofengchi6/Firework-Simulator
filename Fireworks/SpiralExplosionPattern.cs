using System;
using ShapeLibrary;

namespace Fireworks
{
    internal class SpiralExplosionPattern : IExplosionPattern
    {
        private static readonly Random _random = new Random();

        public int NumberOfParticles { get; }
        public Vector LaunchVelocity { get; }
        public Vector ExplosionVelocity { get; }
        public List<Vector> ExplosionDirections { get; }

        public SpiralExplosionPattern(int particles = 80, float spiralTightness = 0.3f)
        {
            NumberOfParticles = particles;
            LaunchVelocity = new Vector(0, -(float)(_random.NextDouble() * 4 + 11));
            ExplosionVelocity = new Vector(0, 0);
            ExplosionDirections = CreateSpiralDirections(particles, spiralTightness);
        }

        private List<Vector> CreateSpiralDirections(int particles, float spiralTightness)
        {
            var directions = new List<Vector>();

            for (int i = 0; i < particles; i++)
            {
                float progress = (float)i / particles;
                float angle = progress * (float)(2 * Math.PI * 3);
                float radius = progress * spiralTightness;
                float speed = 4f + progress * 2f;
                Vector dir = new Vector(
                    (float)(Math.Cos(angle) * speed),
                    (float)(Math.Sin(angle) * speed)
                );

                directions.Add(dir);
            }
            return directions;
        }
    }
}