using System;
namespace ShapeLibrary
{
    public struct Vector : IEquatable<Vector>
    {
        public float X { get; }
        public float Y { get; }
        public Vector(float x, float y)
        {
            X = x;
            Y = y;
        }

        public Vector(Vector vector)
        {
            X = vector.X;
            Y = vector.Y;
        }
        public static Vector operator +(Vector left, Vector right)
        {
            return new Vector(left.X + right.X, left.Y + right.Y);
        }

        public static Vector operator -(Vector left, Vector right)
        {
            return new Vector(left.X - right.X, left.Y - right.Y);
        }

        public static Vector operator *(Vector vector, float scalar)
        {
            return new Vector(vector.X * scalar, vector.Y * scalar);
        }

        public static Vector operator *(float scalar, Vector vector)
        {
            return vector * scalar;
        }

        public static Vector operator /(Vector vector, float scalar)
        {
            if (scalar == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return new Vector(vector.X / scalar, vector.Y / scalar);
        }

        public static bool operator ==(Vector left, Vector right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Vector left, Vector right)
        {
            return !left.Equals(right);
        }

        public bool Equals(Vector other)
        {
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            if (obj is Vector other)
            {
                return Equals(other);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public static float Magnitude(Vector vector)
        {
            return (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
        }

        public static Vector Normalize(Vector vector)
        {
            float magnitude = Magnitude(vector);
            if (magnitude == 0)
            {
                throw new InvalidOperationException("Cannot normalize a zero vector.");
            }
            return new Vector(vector.X / magnitude, vector.Y / magnitude);
        }

        public float Magnitude()
        {
            return Magnitude(this);
        }
        public Vector Normalize()
        {
            return Normalize(this);
        }


    }


}



    


