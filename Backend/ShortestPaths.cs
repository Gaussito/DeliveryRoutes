
using System;
using System.Collections.Generic;

namespace Backend
{
    /// <summary>
    /// Calculates and caches shortest paths using Dijkstra's algorithm.
    /// </summary>
    public class ShortestPaths
    {
        private readonly Graph<string> city;

        private readonly Dictionary<string, PathResult> cache;

        /// <summary>
        /// Stores the distances and predecessors for a source vertex.
        /// </summary>
        private sealed class PathResult
        {
            public Dictionary<string, double> Distances { get; }

            public Dictionary<string, string> Previous { get; }

            public PathResult(
                Dictionary<string, double> distances,
                Dictionary<string, string> previous)
            {
                Distances = distances;
                Previous = previous;
            }
        }

        public ShortestPaths(Graph<string> city)
        {
            this.city = city;

            cache = new Dictionary<string, PathResult>(
                StringComparer.Ordinal
            );
        }

        /// <summary>
        /// Executes Dijkstra's algorithm from a source vertex.
        /// </summary>
        private PathResult RunDijkstra(string source)
        {
            ValidateVertex(source);

            Dictionary<string, double> distances =
                new Dictionary<string, double>(
                    StringComparer.Ordinal
                );

            Dictionary<string, string> previous =
                new Dictionary<string, string>(
                    StringComparer.Ordinal
                );

            // Initialize all distances to infinity.
            foreach (string vertex in city.Vertices)
            {
                distances[vertex] = double.PositiveInfinity;
            }

            // The source has a distance of zero.
            distances[source] = 0;

            PriorityQueue<string, double> queue =
                new PriorityQueue<string, double>();

            queue.Enqueue(source, 0);

            while (queue.TryDequeue(
                out string? current,
                out double currentDistance))
            {
                // Ignore outdated queue entries.
                if (currentDistance > distances[current])
                {
                    continue;
                }

                // Explore outgoing edges.
                foreach (Edge<string> edge in city.GetEdges(current))
                {
                    double newDistance =
                        currentDistance + edge.Weight;

                    // Update the distance if a shorter path is found.
                    if (newDistance < distances[edge.To])
                    {
                        distances[edge.To] = newDistance;

                        previous[edge.To] = current;

                        queue.Enqueue(
                            edge.To,
                            newDistance
                        );
                    }
                }
            }

            return new PathResult(distances, previous);
        }

        /// <summary>
        /// Returns cached results or calculates them if necessary.
        /// </summary>
        private PathResult GetResult(string source)
        {
            if (!cache.TryGetValue(source, out var result))
            {
                result = RunDijkstra(source);

                cache.Add(source, result);
            }

            return result;
        }

        /// <summary>
        /// Returns the shortest distance between two vertices.
        /// </summary>
        public double Distance(string from, string to)
        {
            ValidateVertex(from);
            ValidateVertex(to);

            PathResult result = GetResult(from);

            return result.Distances[to];
        }

        /// <summary>
        /// Checks whether a destination is reachable.
        /// </summary>
        public bool IsReachable(string from, string to)
        {
            return !double.IsPositiveInfinity(
                Distance(from, to)
            );
        }

        /// <summary>
        /// Reconstructs the shortest path between two vertices.
        /// </summary>
        public List<string> PathBetween(
            string from,
            string to)
        {
            ValidateVertex(from);
            ValidateVertex(to);

            PathResult result = GetResult(from);

            List<string> path = new List<string>();

            // Return an empty path if the destination is unreachable.
            if (double.IsPositiveInfinity(result.Distances[to]))
            {
                return path;
            }

            string current = to;

            path.Add(current);

            // Follow predecessors from destination to source.
            while (current != from)
            {
                current = result.Previous[current];

                path.Add(current);
            }

            // Reverse the path to obtain the correct travel order.
            path.Reverse();

            return path;
        }

        /// <summary>
        /// Precomputes shortest paths from relevant locations.
        /// </summary>
        public void Precompute(IEnumerable<string> locations)
        {
            foreach (string location in locations)
            {
                GetResult(location);
            }
        }

        /// <summary>
        /// Validates reachability between all required locations.
        /// </summary>
        public void ValidateReachability(
            string start,
            IReadOnlyList<Package> packages)
        {
            ValidateVertex(start);

            HashSet<string> taskLocations =
                new HashSet<string>(StringComparer.Ordinal);

            foreach (Package package in packages)
            {
                taskLocations.Add(package.Pickup);
                taskLocations.Add(package.Delivery);
            }

            HashSet<string> relevantLocations =
                new HashSet<string>(
                    taskLocations,
                    StringComparer.Ordinal
                );

            relevantLocations.Add(start);

            // Precompute distances from all relevant locations.
            Precompute(relevantLocations);

            // Validate reachability from the starting location.
            foreach (string destination in taskLocations)
            {
                if (!IsReachable(start, destination))
                {
                    throw new InvalidOperationException(
                        $"Location '{destination}' is not " +
                        $"reachable from '{start}'."
                    );
                }
            }

            // Validate reachability between task locations.
            foreach (string from in taskLocations)
            {
                foreach (string to in taskLocations)
                {
                    if (!IsReachable(from, to))
                    {
                        throw new InvalidOperationException(
                            $"No path exists from '{from}' to '{to}'."
                        );
                    }
                }
            }
        }

        /// <summary>
        /// Returns the number of cached source vertices.
        /// </summary>
        public int CachedSources => cache.Count;

        /// <summary>
        /// Validates that a vertex exists in the city graph.
        /// </summary>
        private void ValidateVertex(string vertex)
        {
            if (!city.ContainsVertex(vertex))
            {
                throw new ArgumentException(
                    $"Vertex '{vertex}' does not exist."
                );
            }
        }
    }
}
