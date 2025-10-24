using System;
using ShapeLibrary;
namespace Fireworks
{
    public class FireworkFactory
    {
        private static Random _random = new Random();
        public static IFirework CreateFirework()
        {
            return new Firework(1280, 720, Colour.RandomColour(), new ExplosionPattern());
        }
    }
}