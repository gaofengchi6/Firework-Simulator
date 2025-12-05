using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworkTests
{
    [TestClass]
    public class ShapeExplosionPatternTests
    {
        [TestMethod]
        public void Constructor_ShouldInitializeCorrectProperties()
        {
            var circle = ShapesFactory.CreateCircle(0, 0, 30f, new Colour(255, 0, 0), 40);
            var pattern = new ShapeExplosionPattern(circle);
            Assert.IsNotNull(pattern.ExplosionDirections);
            Assert.IsTrue(pattern.NumberOfParticles > 0);
            Assert.IsTrue(pattern.LaunchVelocity.Y < 0, "Launch should be upward");
            Assert.IsTrue(pattern.ExplosionVelocity.Y < 0, "Explosion should be upward");
        }

        [TestMethod]
        public void ExplosionDirectionsFromCircle_ShouldCalculateCorrectly()
        {
            var circle = ShapesFactory.CreateCircle(0, 0, 30f, new Colour(255, 0, 0), 8);
            var pattern = new ShapeExplosionPattern(circle, pointsPerEdge: 2, includeVertices: true);
            Assert.AreEqual(24, pattern.NumberOfParticles);
            Assert.AreEqual(24, pattern.ExplosionDirections.Count);
        }


        [TestMethod]
        public void Magnitude_ShouldAffectsDirections()
        {
            var circle = ShapesFactory.CreateCircle(0, 0, 30f, new Colour(255, 0, 0), 4);
            var weakPattern = new ShapeExplosionPattern(circle, magnitude: 2f);
            var strongPattern = new ShapeExplosionPattern(circle, magnitude: 10f);
            float weakMagnitude = weakPattern.ExplosionDirections.Average(v => v.Magnitude());
            float strongMagnitude = strongPattern.ExplosionDirections.Average(v => v.Magnitude());

            Assert.IsTrue(strongMagnitude > weakMagnitude,
                $"Strong pattern magnitude ({strongMagnitude}) should be greater than weak ({weakMagnitude})");
        }

        [TestMethod]
        public void Rectangel_ShouldHaveFourVerticesOnly()
        {
            var rectangle = ShapesFactory.CreateRectangle(0, 0, 40f, 30f, new Colour(255, 0, 0));
            var pattern = new ShapeExplosionPattern(rectangle, pointsPerEdge: 0, includeVertices: true);
            Assert.AreEqual(4, pattern.NumberOfParticles);
        }
    }

}