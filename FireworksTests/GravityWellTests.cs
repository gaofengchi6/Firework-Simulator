using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System;

namespace FireworkTests
{
    [TestClass]
    public class GravityWellTests
    {
        [TestMethod]
        public void Constructor_ShouldInitializeCorrectProperties()
        {
            var gravityWell = new GravityWell();
            Assert.AreEqual(new Vector(0, 0), gravityWell.Position);
            Assert.AreEqual(2000f, gravityWell.Strength);
            Assert.AreEqual(100f, gravityWell.Radius);
            Assert.IsFalse(gravityWell.IsActive);
            Assert.IsNotNull(gravityWell.Circle);
        }

        [TestMethod]
        public void UpdatePosition_ShouldUpdateCircle()
        {
            var gravityWell = new GravityWell();
            var newPosition = new Vector(100, 200);
            gravityWell.UpdatePosition(newPosition);
            Assert.AreEqual(newPosition, gravityWell.Position);
            Assert.AreEqual(newPosition.X, gravityWell.Circle.Center.X, 0.001f);
            Assert.AreEqual(newPosition.Y, gravityWell.Circle.Center.Y, 0.001f);
        }

        [TestMethod]
        public void InactiveForce_ShouldBeZero()
        {
            var gravityWell = new GravityWell();
            gravityWell.IsActive = false;
            var particlePosition = new Vector(50, 50);
            var force = gravityWell.CalculateForce(particlePosition);
            Assert.AreEqual(new Vector(0, 0), force);
        }

        [TestMethod]
        public void ForceOutsideRadius_ShouldBeZero()
        {
            var gravityWell = new GravityWell();
            gravityWell.IsActive = true;
            gravityWell.Position = new Vector(0, 0);
            gravityWell.Radius = 50f;
            var farPosition = new Vector(100, 100);
            var force = gravityWell.CalculateForce(farPosition);
            Assert.AreEqual(new Vector(0, 0), force);
        }

        [TestMethod]
        public void CalculateForce_ShouldPointsToWell()
        {
            var gravityWell = new GravityWell();
            gravityWell.IsActive = true;
            gravityWell.Position = new Vector(100, 100);
            var particlePosition = new Vector(90, 110);
            var force = gravityWell.CalculateForce(particlePosition);
            Assert.IsTrue(force.X > 0, "Should pull right toward X=100");
            Assert.IsTrue(force.Y < 0, "Should pull down toward Y=100");
        }
    }
}