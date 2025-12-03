using ShapeLibrary;
using System.Diagnostics;
namespace Fireworks;

internal class Firework : IFirework
{
    private static readonly Random _random = new Random();
    private readonly int _width, _height;
    private readonly IExplosionPattern _pattern;
    private readonly GravityWell _gravityWell;
    public IParticle Launcher { get; set; }
    public bool Exploded { get; private set; }
    public List<IParticle> Particles { get; private set; }
    public Firework(int width, int height, Colour colour, IExplosionPattern pattern, GravityWell gravityWell = null)
    {
        _width = width;
        _height = height;
        _pattern = pattern;
        _gravityWell = gravityWell;
        Particles = new List<IParticle>();

        float x = _random.Next(0, width);
        float y = height;
        float lifespan = _random.Next(15, 100);

        Launcher = new Particle(x, y, colour, lifespan, pattern.LaunchVelocity);
    }
    public Firework(int width, int height, float x, float y, Colour colour, float lifespan, IExplosionPattern pattern, GravityWell gravityWell = null)
    {
        _width = width;
        _height = height;
        _pattern = pattern;
        _gravityWell = gravityWell;
        Particles = new List<IParticle>();

        Launcher = new Particle(x, y, colour, lifespan, pattern.LaunchVelocity);
    }
    public void Update()
    {
        if (!Exploded)
        {
            Launcher.Update();
            if (Launcher.Done || Launcher.Velocity.Y >= 0)
                Explode();
        }
        else
        {
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                Particles[i].Update();
                if (Particles[i].Done)
                    Particles.RemoveAt(i);
            }
        }
    }
    public void Launch()
    {
    }
    private void Explode()
    {
        Exploded = true;
        var baseVelocity = Launcher.Velocity;

        for (int i = 0; i < _pattern.NumberOfParticles; i++)
        {
            Vector explosionVel;

            if (_pattern is ShapeExplosionPattern shapePattern)
            {
                explosionVel = shapePattern.ExplosionDirections[i];
            }
            else if (_pattern is SpiralExplosionPattern spiralPattern)
            {
                explosionVel = spiralPattern.ExplosionDirections[i];
            }
            else
            {
                float angle = (float)(i * (2 * Math.PI / _pattern.NumberOfParticles));
                float speed = (float)(_random.NextDouble() * 3 + 2);
                explosionVel = new Vector(
                    (float)Math.Cos(angle) * speed,
                    (float)Math.Sin(angle) * speed
                );
            }

            var particle = new Particle(
                Launcher.Position.X,
                Launcher.Position.Y,
                Colour.RandomColour(),
                _random.Next(15, 100),
                baseVelocity + explosionVel,
                _gravityWell
            );

            Particles.Add(particle);
        }
    }
}