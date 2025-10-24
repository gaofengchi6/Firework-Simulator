using ShapeLibrary;
using System;

namespace Fireworks
{
    sealed class ExplosionPattern : IExplosionPattern
    {
        private static readonly Random random = new Random();

        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }

        public ExplosionPattern()
        {
            NumberOfParticles = random.Next(60, 101);

            float angle = (float)(random.NextDouble() * 2 * Math.PI);
            float speed = (float)(random.NextDouble() * 5f + 2f);
            ExplosionVelocity = new Vector(
                (float)(Math.Cos(angle) * speed),
                (float)(Math.Sin(angle) * speed)
            );

            LaunchVelocity = new Vector(0, -(float)(random.NextDouble() * 5f + 11f)); 
        }
    }
}
