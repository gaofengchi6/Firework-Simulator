using ShapeLibrary;
namespace Fireworks
{
    public static class ParticleFactory
    {
        private static readonly Random _random = new Random();

        public static IParticle Create(float x, float y, Colour colour)
        {
            float vx = (float)(_random.NextDouble() * 20 - 10); 
            float vy = (float)(_random.NextDouble() * 20 - 10);
            var velocity = new Vector(vx, vy);
            return new Particle(x, y, colour, 255f, velocity);
        }
    }
}
