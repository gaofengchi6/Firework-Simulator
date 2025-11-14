using System;
using ShapeLibrary;
namespace Fireworks
{
    public class FireworkFactory
    {
        private static readonly Random _random = new Random();
        public static IFirework CreateFirework()
        {
            return new Firework(1280, 720, Colour.RandomColour(), new ExplosionPattern());
        }
        public static IFirework CreateCircleFirework()
        {
            var circle = ShapesFactory.CreateCircle(0, 0,(float) _random.Next(10,50), Colour.RandomColour(), 60);
            var pattern = new ShapeExplosionPattern(circle, magnitude: 5f);
            return new Firework(1280, 720, Colour.RandomColour(), pattern);
        }
        public static IFirework CreateRectangleFireWork()
        {
            var rectangle = ShapesFactory.CreateRectangle(0, 0, (float)_random.Next(10, 50), (float)_random.Next(10, 50), Colour.RandomColour());
            var pattern = new ShapeExplosionPattern(rectangle, magnitude: 5f);
            return new Firework(1280, 720, Colour.RandomColour(), pattern);
        }
        public static IFirework CreateStarFirework()
        {
            var star = ShapesFactory.CreateStar(0, 0, (float)_random.Next(10, 50), (float)_random.Next(3, 15), Colour.RandomColour(), points: 5);
            var pattern = new ShapeExplosionPattern(star, magnitude: 5f);
            return new Firework(1280, 720, Colour.RandomColour(), pattern);
        }
    }
}