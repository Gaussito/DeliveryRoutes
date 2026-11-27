
using System;

namespace Backend
{
    /// <summary>
    /// Represents a weighted edge between two vertices.
    /// </summary>
    public class Edge<T> where T : notnull
    {
        public T From { get; }

        public T To { get; }

        public double Weight { get; }

        public Edge(T from, T to, double weight)
        {
            if (double.IsNaN(weight) ||
                double.IsInfinity(weight) ||
                weight <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(weight),
                    "Edge weight must be a finite positive number."
                );
            }

            From = from;
            To = to;
            Weight = weight;
        }

        public override string ToString()
        {
            return $"{From} -> {To} ({Weight} m)";
        }
    }
}
