using System;
using ShapeLibrary;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FireworksTests")]
[assembly: InternalsVisibleTo("FireworksSimulationBenchmarking")]
namespace Fireworks
{
    internal class Particle : IParticle
    {
        private static readonly Vector _gravity = new Vector(0f, 0.2f);
        private float _lifespan;

        public Vector Position { get; private set; }
        public Vector Velocity { get; private set; }
        public Vector Acceleration { get; private set; }
        public Colour Colour { get; private set; }
        public ICircle Circle { get; private set; }

        public bool Done => _lifespan <= 0;

        private readonly GravityWell _gravityWell;

        public Particle(float x, float y, Colour colour, float initialLifespan, Vector initialVelocity, GravityWell gravityWell = null)
        {
            Position = new Vector(x, y);
            Velocity = initialVelocity;
            Acceleration = new Vector(0f, 0f);
            Colour = colour;
            _lifespan = initialLifespan;
            _gravityWell = gravityWell;

            Circle = ShapesFactory.CreateCircle(x, y, 2f, colour, 10);
        }

        public void ApplyGravity()
        {
            Acceleration = _gravity;
        }

        public void ApplyGravityWellForce()
        {
            if (_gravityWell != null && _gravityWell.IsActive)
            {
                Vector wellForce = _gravityWell.CalculateForce(Position);
                Acceleration += wellForce;
            }
        }


        public void ApplyVelocity(Vector velocity)
        {
            Velocity += velocity;
        }


        public void Update()
        {
            ApplyGravity();
            ApplyGravityWellForce();

            Velocity += Acceleration;
            Position += Velocity;

            Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, 1.5f, Colour, 10);
            Acceleration = new Vector(0, 0);
            _lifespan -= 1f;
        }
    }
}
