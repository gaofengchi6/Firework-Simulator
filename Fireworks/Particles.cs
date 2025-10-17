using System;
using ShapeLibrary;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FireworksTests")]
namespace Fireworks
{
    internal class Particle : IParticle
    {
        private static readonly Vector Gravity = new Vector(0f, 0.2f);
        public float Lifespan { get; private set; }
        public Vector Position { get; private set; }
        public Vector Velocity { get; private set; }
        public Vector Acceleration { get; private set; }
        public Colour Colour { get; private set; }
        public ICircle Circle { get; private set; }

        public bool Done => _lifespan <= 0;

        public Particle(float x, float y, Colour colour, float initialLifespan, Vector initialVelocity)
        {
            Position = new Vector(x, y);
            Velocity = initialVelocity;
            Acceleration = new Vector(0f, 0f);
            Colour = colour;
            Lifespan = initialLifespan;

            Circle = ShapesFactory.CreateCircle(x, y, 2f, colour, 10);
        }

        public void ApplyGravity()
        {
            Acceleration = Gravity;
        }


        public void ApplyVelocity(Vector velocity)
        {
            Velocity += velocity;
        }


        public void Update()
        {
            ApplyGravity();

            Velocity += Acceleration;
            Position += Velocity;

            Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, 2f, Colour, 10);
            Acceleration = new Vector(0, 0);
            Lifespan -= 1f;
        }
    }
}