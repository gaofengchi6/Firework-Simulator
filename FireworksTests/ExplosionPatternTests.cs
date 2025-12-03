using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworksTests
{
    [TestClass]
    public class ExplosionPatternTests
    {
        [TestMethod]
        public void Constructor_ShouldInitializeCorrectProperties()
        {
            var pattern = new ExplosionPattern();
            Assert.IsTrue(pattern.NumberOfParticles >= 60 && pattern.NumberOfParticles <= 100);
            Assert.IsNotNull(pattern.ExplosionVelocity);
            Assert.IsNotNull(pattern.LaunchVelocity);
            Assert.IsTrue(pattern.LaunchVelocity.Y < 0, "Launch velocity should be upward (negative Y)");
        }

        [TestMethod]
        public void Constructor_ShouldInitializeCorrectLaunchVelocity()
        {
            var pattern = new ExplosionPattern();
            Assert.IsTrue(pattern.LaunchVelocity.Y <= -11f, "Minimum upward velocity should be -11");
            Assert.IsTrue(pattern.LaunchVelocity.Y >= -16f, "Maximum upward velocity should be -16");
        }

        [TestMethod]
        public void ExplosionVelocity_ShouldHaveCorrectMagnitude()
        {
            var pattern = new ExplosionPattern();
            float magnitude = (float)Math.Sqrt(
                pattern.ExplosionVelocity.X * pattern.ExplosionVelocity.X +
                pattern.ExplosionVelocity.Y * pattern.ExplosionVelocity.Y
            );
            Assert.IsTrue(magnitude >= 2f && magnitude <= 7f);
        }
    }
}