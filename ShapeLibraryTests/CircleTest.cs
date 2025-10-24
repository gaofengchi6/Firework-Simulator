using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
namespace ShapeLibraryTests
{
    [TestClass]
    public class CircleTests
    {
        [TestMethod]
        public void Constructor_ShouldAssignPropertiesCorrectly()
        {
            float cx = 10f, cy = 20f, radius = 5f;
            int points = 8;
            Colour colour = new Colour(100, 150, 200);
            var circle = new Circle(cx, cy, radius, colour, points);

            Assert.AreEqual(cx, circle.Center.X);
            Assert.AreEqual(cy, circle.Center.Y);
            Assert.AreEqual(radius, circle.Radius);
            Assert.AreEqual(points, circle.NumberOfPoints);
            Assert.AreEqual(colour, circle.Colour);
        }

        [TestMethod]
        public void Vertices_ShouldHaveCorrectNumberOfPoints()
        {
            var circle = new Circle(0, 0, 10f, new Colour(255, 0, 0), 12);
            List<Vector> vertices = circle.Vertices;
            Assert.AreEqual(12, vertices.Count);
        }
        [TestMethod]
        public void Vertices_ShouldBeAtRadiusDistanceFromCenter()
        {
            float cx = 0, cy = 0, radius = 10f;
            int n = 8;
            var circle = new Circle(cx, cy, radius, new Colour(0, 255, 0), n);
            var vertices = circle.Vertices;
            foreach (var v in vertices)
            {
                float dx = v.X - cx;
                float dy = v.Y - cy;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                Assert.IsTrue(Math.Abs(dist - radius) < 0.001f);
            }
        }

        [TestMethod]
        public void Vertices_ShouldBeCached()
        {
            var circle = new Circle(5, 5, 10f, new Colour(255, 255, 255), 6);
            var first = circle.Vertices;
            var second = circle.Vertices;
            Assert.AreSame(first, second);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_ShouldThrow_WhenRadiusIsNegative()
        {
            _ = new Circle(0, 0, -1f, new Colour(255, 0, 0), 6);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_ShouldThrow_WhenNumberOfPointsIsLessThanThree()
        {
            _ = new Circle(0, 0, 5f, new Colour(255, 0, 0), 2);
        }

        
    }
}