using System;
namespace ShapeLibrary
{
    public struct Colour : IEquatable<Colour>
    {
        public int Red { get; }
        public int Green { get; }
        public int Blue { get; }

        public Colour(int red, int green, int blue)
        {
            Red = ControlValue(red);
            Green = ControlValue(green);
            Blue = ControlValue(blue);
        }

        public static Colour operator +(Colour left, Colour right)
        {
            int red = ControlValue(left.Red + right.Red);
            int green = ControlValue(left.Green + right.Green);
            int blue = ControlValue(left.Blue + right.Blue);

            return new Colour(red, green, blue);
        }

        public static Colour operator -(Colour left, Colour right)
        {
            int red = ControlValue(left.Red - right.Red);
            int green = ControlValue(left.Green - right.Green);
            int blue = ControlValue(left.Blue - right.Blue);

            return new Colour(red, green, blue);
        }

        public static Colour operator *(Colour colour, int scalar)
        {
            int red = ControlValue(colour.Red * scalar);
            int green = ControlValue(colour.Green * scalar);
            int blue = ControlValue(colour.Blue * scalar);

            return new Colour(red, green, blue);
        }

        public static Colour operator *(int scalar, Colour colour)
        {
            return colour * scalar;
        }

        public static bool operator ==(Colour left, Colour right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Colour left, Colour right)
        {
            return !left.Equals(right);
        }

        public bool Equals(Colour other)
        {
            return Red == other.Red && Green == other.Green && Blue == other.Blue;
        }

        public override bool Equals(object obj)
        {
            return obj is Colour other && Equals(other);
        }

        public override int GetHashCode()
        {
            return (Red << 16) | (Green << 8) | Blue;
        }

        public override string ToString()
        {
            return $"({Red}, {Green}, {Blue})";
        }

        private static int ControlValue(int value)
        {
            if (value < 0)
                return 0;
            if (value > 255)
                return 255;
            return value;
        }

        public static Colour RandomColour()
        {
            Random random = new Random();
            int red = random.Next(0, 256);
            int green = random.Next(0, 256);
            int blue = random.Next(0, 256);
            return new Colour(red, green, blue);
        }
    }
}