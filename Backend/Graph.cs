
using System;
using System.Collections.Generic;

namespace Backend
{
    /// <summary>
    /// Represents a weighted graph using an adjacency list.
    /// </summary>
    public class Graph<T> where T : notnull
    {
        private readonly Dictionary<T, List<Edge<T>>> adjacencyList;

        public bool Directed { get; }

        public int VertexCount => adjacencyList.Count;

        public int EdgeCount { get; private set; }

        public IEnumerable<T> Vertices => adjacencyList.Keys;

        public Graph(bool directed = true)
        {
            Directed = directed;
            adjacencyList = new Dictionary<T, List<Edge<T>>>();
            EdgeCount = 0;
        }

        /// <summary>
        /// Adds a vertex if it does not already exist.
        /// </summary>
        public void AddVertex(T vertex)
        {
            if (!adjacencyList.ContainsKey(vertex))
            {
                adjacencyList.Add(vertex, new List<Edge<T>>());
            }
        }

        /// <summary>
        /// Checks whether a vertex exists.
        /// </summary>
        public bool ContainsVertex(T vertex)
        {
            return adjacencyList.ContainsKey(vertex);
        }

        /// <summary>
        /// Adds a weighted edge to the graph.
        /// </summary>
        public void AddEdge(T from, T to, double weight)
        {
            Edge<T> edge = new Edge<T>(from, to, weight);

            AddVertex(from);
            AddVertex(to);

            adjacencyList[from].Add(edge);
            EdgeCount++;

            if (!Directed &&
                !EqualityComparer<T>.Default.Equals(from, to))
            {
                adjacencyList[to].Add(
                    new Edge<T>(to, from, weight)
                );

                EdgeCount++;
            }
        }

        /// <summary>
        /// Checks whether a directed edge exists.
        /// </summary>
        public bool ContainsEdge(T from, T to)
        {
            if (!adjacencyList.TryGetValue(from, out var edges))
            {
                return false;
            }

            foreach (Edge<T> edge in edges)
            {
                if (EqualityComparer<T>.Default.Equals(edge.To, to))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns all outgoing edges from a vertex.
        /// </summary>
        public IReadOnlyList<Edge<T>> GetEdges(T vertex)
        {
            if (!adjacencyList.TryGetValue(vertex, out var edges))
            {
                throw new KeyNotFoundException(
                    $"Vertex '{vertex}' does not exist."
                );
            }

            return edges.AsReadOnly();
        }

        /// <summary>
        /// Prints the adjacency list of the graph.
        /// </summary>
        public void PrintGraph()
        {
            foreach (T vertex in adjacencyList.Keys)
            {
                Console.Write($"{vertex}: ");

                foreach (Edge<T> edge in adjacencyList[vertex])
                {
                    Console.Write(
                        $"[{edge.To}, {edge.Weight} m] "
                    );
                }

                Console.WriteLine();
            }
        }
    }
}
