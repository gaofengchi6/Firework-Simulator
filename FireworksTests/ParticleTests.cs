using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworksTests
{
    [TestClass]
    public class ParticleTests
    {
        [TestMethod]
        public void Constructor_ShouldInitializeCorrectProperties()
        {
            float x = 100f, y = 200f;
            var colour = new Colour(255, 0, 0);
            float lifespan = 255f;
            var velocity = new Vector(1f, -2f);
            var particle = new Particle(x, y, colour, lifespan, velocity);
            Assert.AreEqual(x, particle.Position.X);
            Assert.AreEqual(y, particle.Position.Y);
            Assert.AreEqual(velocity, particle.Velocity);
            Assert.AreEqual(colour, particle.Colour);
            Assert.IsNotNull(particle.Circle);
        }

        [TestMethod]
        public void ApplyGravity_ShouldSetAccelerationToConstant()
        {
            var particle = new Particle(0f, 0f, new Colour(0, 255, 0), 100f, new Vector(0, 0));
            particle.ApplyGravity();
            Assert.AreEqual(new Vector(0f, 0.2f), particle.Acceleration);
        }

        [TestMethod]
        public void ApplyVelocity_ShouldIncreaseVelocity()
        {
            var particle = new Particle(0f, 0f, new Colour(0, 255, 0), 100f, new Vector(1, 1));
            particle.ApplyVelocity(new Vector(2, 3));
            Assert.AreEqual(new Vector(3, 4), particle.Velocity);
        }

        [TestMethod]
        public void Update_ShouldApplyGravityAndMoveParticle()
        {
            var particle = new Particle(0f, 0f, new Colour(0, 255, 0), 100f, new Vector(0, -1));
            particle.Update();
            Assert.AreEqual(new Vector(0, -0.8f), particle.Velocity);
            Assert.AreEqual(new Vector(0, -0.8f), particle.Position);
            Assert.AreEqual(new Vector(0, 0), particle.Acceleration);
            Assert.AreEqual(particle.Position.X, particle.Circle.Center.X);
            Assert.AreEqual(particle.Position.Y, particle.Circle.Center.Y);
        }

        [TestMethod]
        public void Update_ShouldDecreaseLifespan_AndMarkDoneWhenZero()
        {
            var particle = new Particle(0f, 0f, new Colour(0, 255, 0), 2f, new Vector(0, 0));
            particle.Update(); 
            Assert.IsFalse(particle.Done, "Particle should still be alive at lifespan = 1");
            particle.Update();
            Assert.IsTrue(particle.Done, "Particle should be done when lifespan reaches 0");
        }

        [TestMethod]
        public void Circle_ShouldUpdateToMatchNewPosition()
        {
            var particle = new Particle(5f, 10f, new Colour(200, 200, 0), 255f, new Vector(0, -1));
            particle.Update(); 
            var circle = particle.Circle;
            Assert.AreEqual(particle.Position.X, circle.Center.X, 0.001, "Circle X should match particle position X");
            Assert.AreEqual(particle.Position.Y, circle.Center.Y, 0.001, "Circle Y should match particle position Y");
        }
    }
}
