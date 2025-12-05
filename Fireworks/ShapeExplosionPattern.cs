using System;
using System.Collections.Generic;
using ShapeLibrary;

namespace Fireworks
{
    internal class ShapeExplosionPattern : IExplosionPattern
    {
        private static readonly Random _random = new Random();

        public int NumberOfParticles { get; }
        public Vector LaunchVelocity { get; }
        public Vector ExplosionVelocity { get; }

        public List<Vector> ExplosionDirections { get; }

        public ShapeExplosionPattern(IShape shape, float magnitude = 5f, int pointsPerEdge = 3, bool includeVertices = true)
        {
            LaunchVelocity = new Vector(0, -(float)(_random.NextDouble() *5 + 11));
            ExplosionVelocity = new Vector(0, -magnitude);
            ExplosionDirections = ConvertVerticesToDirections(shape, magnitude, pointsPerEdge, includeVertices);

            NumberOfParticles = ExplosionDirections.Count;
        }

        private List<Vector> ConvertVerticesToDirections(IShape shape, float magnitude, int pointsPerEdge, bool includeVertices)
        {
            var dirs = new List<Vector>();
            // Calculate center
            float cx = 0, cy = 0;
            foreach (var v in shape.Vertices)
            {
                cx += v.X;
                cy += v.Y;
            }
            cx /= shape.Vertices.Count;
            cy /= shape.Vertices.Count;
            // Process each edge
            for (int i = 0; i < shape.Vertices.Count; i++)
            {
                Vector start = shape.Vertices[i];
                Vector end = shape.Vertices[(i + 1) % shape.Vertices.Count];
                if (includeVertices)
                {
                    // Add the start vertex
                    AddDirectionFromPoint(dirs, start, cx, cy, magnitude);
                }
                //  points along the edge
                for (int j = 1; j <= pointsPerEdge; j++)
                {
                    float t = (float)j / (pointsPerEdge + 1);
                    Vector interpolatedPoint = new Vector(
                        start.X + (end.X - start.X) * t,
                        start.Y + (end.Y - start.Y) * t
                    );
                    AddDirectionFromPoint(dirs, interpolatedPoint, cx, cy, magnitude);
                }
            }
            return dirs;
        }
        private void AddDirectionFromPoint(List<Vector> directions, Vector point, float cx, float cy, float magnitude)
        {
            Vector dir = new Vector(point.X - cx, point.Y - cy);
            // Scale by magnitude while keeping proportions
            float length = (float)Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
            if (length > 0)
            {
                float scale = magnitude / 50f;
                dir *= scale;
            }
            // little randomness, avoid shape breaking
            dir += new Vector(
                (float)(_random.NextDouble() * 0.05 - 0.025f),
                (float)(_random.NextDouble() * 0.05 - 0.025f)
            );
            directions.Add(dir);
        }
    }
}