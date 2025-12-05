using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworkTests
{
    [TestClass]
    public class FireworkTests
    {
        [TestMethod]
        public void Constructor_ShouldInitializeCorrectProperties()
        {
            var colour = new Colour(255, 0, 0);
            var pattern = new ExplosionPattern();
            var firework = new Firework(1280, 720, colour, pattern);
            Assert.IsNotNull(firework.Launcher);
            Assert.IsFalse(firework.Exploded);
            Assert.IsNotNull(firework.Particles);
            Assert.AreEqual(0, firework.Particles.Count);
        }

        [TestMethod]
        public void Update_ShouldMoveLauncher()
        {
            var colour = new Colour(255, 0, 0);
            var pattern = new ExplosionPattern();
            var firework = new Firework(1280, 720, colour, pattern);
            var initialPosition = firework.Launcher.Position;
            var initialVelocity = firework.Launcher.Velocity;
            firework.Update();
            Assert.AreNotEqual(initialPosition, firework.Launcher.Position);
        }

        [TestMethod]
        public void Explode_ShouldCreatesParticles()
        {
            var colour = new Colour(255, 0, 0);
            var pattern = new ExplosionPattern();
            var firework = new Firework(1280, 720, colour, pattern);
            firework.Launcher = new Particle(640, 360, colour, 0, pattern.LaunchVelocity);
            firework.Update();
            Assert.IsTrue(firework.Exploded);
            Assert.IsTrue(firework.Particles.Count > 0);
            Assert.IsTrue(firework.Particles.Count <= 100);
        }

        [TestMethod]
        public void Update_ShouldRemoveDoneParticles()
        {
            var colour = new Colour(255, 0, 0);
            var pattern = new ExplosionPattern();
            var firework = new Firework(1280, 720, colour, pattern);
            var doneParticle = new Particle(0, 0, colour, 0, new Vector(0, 0));
            firework.Particles.Add(doneParticle);
            firework.Exploded = true;
            firework.Update();
            Assert.AreEqual(0, firework.Particles.Count);
        }

        [TestMethod]
        public void ExplodeWithShapePattern_ShouldCreateCorrectParticleCount()
        {
            var colour = new Colour(255, 0, 0);
            var circle = ShapesFactory.CreateCircle(0, 0, 30f, colour, 40);
            var pattern = new ShapeExplosionPattern(circle);
            var firework = new Firework(1280, 720, colour, pattern);
            firework.Launcher = new Particle(640, 360, colour, 0, pattern.LaunchVelocity);
            firework.Update();
            Assert.AreEqual(pattern.NumberOfParticles, firework.Particles.Count);
        }

        [TestMethod]
        public void WhenVelocityPositive_ShouldExplode()
        {
            var colour = new Colour(255, 0, 0);
            var pattern = new ExplosionPattern();
            var firework = new Firework(1280, 720, colour, pattern);
            firework.Launcher = new Particle(640, 360, colour, 100, new Vector(0, 1));
            firework.Update();
            Assert.IsTrue(firework.Exploded, "Should explode when velocity.Y >= 0");
        }
    }
}