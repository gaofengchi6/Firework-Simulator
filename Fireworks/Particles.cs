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

        public bool Done => _lifespan <= 0f;

        private readonly GravityWell _gravityWell;

        // remember whether the circle supports MoveTo
        private readonly Action<ICircle, float, float> _fastMove;

        public Particle(float x, float y, Colour colour, float initialLifespan, Vector initialVelocity, GravityWell gravityWell = null)
        {
            Position = new Vector(x, y);
            Velocity = initialVelocity;
            Acceleration = new Vector(0f, 0f);
            Colour = colour;
            _lifespan = initialLifespan;
            _gravityWell = gravityWell;

            Circle = ShapesFactory.CreateCircle(x, y, 1.5f, colour, 10);
            // detect MoveTo support
            _fastMove = ResolveMoveMethod(Circle);
        }

        private static Action<ICircle, float, float> ResolveMoveMethod(ICircle c)
        {
            // look for a MoveTo() method
            var method = c.GetType().GetMethod("MoveTo");
            if (method != null)
            {
                return (circle, x, y) =>
                    method.Invoke(circle, new object[] { x, y });
            }
            // if doesn't support that, recreate circle
            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ApplyGravity()
        {
            Acceleration = _gravity;
        }
        // Improve performance for frequently called 
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ApplyGravityWellForce()
        {
            if (_gravityWell != null && _gravityWell.IsActive)
                Acceleration += _gravityWell.CalculateForce(Position);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

            if (_fastMove != null)
            {
                // mutate existing circle
                _fastMove(Circle, Position.X, Position.Y);
            }
            else
            {
                // recreate circle only if needed
                Circle = ShapesFactory.CreateCircle(
                    Position.X, Position.Y, 1.5f, Colour, 10
                );
            }

            Acceleration = default;
            _lifespan -= 1f;
        }
    }
}
