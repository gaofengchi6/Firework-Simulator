namespace Fireworks
internal class Firework : IFirework
{
    public float Width {  get; set; }
    public float Height {  get; set; }
    public Particle LaunchParticle { get; set; }
    private List<IParticle> _explodedParticles;
    public IExplosionPattern ExplosionPattern { get; set; }
    public Firework(float width, float height, Colour colour, IExplosionPattern explosionPattern) 
    {
        Width = width;
        Height = height;
        ExplosionPattern = explosionPattern;
        float lifespan = Random.Range(15f, 100f);
        float x = Random.Range(0f, width);
        float y = Random.Range(0f, height);
        LaunchParticle = new Particle(x, y, colour, lifespan,explosionPattern.LaunchVelocity);
    }
    public Firework(fload width, float height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern) 
    {
        Width = width;
        Height = height;
        ExplosionPattern = explosionPattern;
        LaunchParticle = new Particle(x, y, colour, lifespan, explosionPattern.LaunchVelocity);
    }

    public void Explode()
    {
        if (LaunchParticle.Lifespan <= 0)
        {
            _explodedParticles = new List<IParticle>(ExplosionPattern.NumberOfParticles);
            float lifespan = Random.Range(15f, 100f);
            foreach (Particle particle in _explodedParticles)
            {
                particle = new Particle(LaunchParticle.x,  LaunchParticle.y, LaunchParticle.Colour, lifespan, ExplosionPattern.ExplosionVelocity)
            }
        }
    }


}