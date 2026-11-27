
using System;
using System.Collections.Generic;
using Backend;

namespace DeliveryRoutes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("        DELIVERY ROUTES SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine();

            try
            {
                TestShortestPaths(
                    "city.txt",
                    "packages.txt",
                    "D",
                    "AQ",
                    "BS"
                );

                Console.WriteLine();

                TestShortestPaths(
                    "city_mini.txt",
                    "packages_mini.txt",
                    "A",
                    "A",
                    "D"
                );

                Console.WriteLine();

                TestUnreachableVertex();
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"Error: {exception.Message}"
                );

                Environment.ExitCode = 1;
            }
        }

        /// <summary>
        /// Tests shortest paths using city and package files.
        /// </summary>
        static void TestShortestPaths(
            string cityPath,
            string packagePath,
            string start,
            string from,
            string to)
        {
            Console.WriteLine($"City file: {cityPath}");
            Console.WriteLine($"Package file: {packagePath}");

            Graph<string> city = CityFile.Load(
                cityPath,
                out int streetCount,
                out int oneWayCount,
                out int twoWayCount
            );

            List<Package> packages = PackageFile.Load(
                packagePath,
                city
            );

            ShortestPaths shortestPaths =
                new ShortestPaths(city);

            // Validate all required locations.
            shortestPaths.ValidateReachability(
                start,
                packages
            );

            Console.WriteLine();
            Console.WriteLine("Files loaded successfully.");
            Console.WriteLine("Reachability validation passed.");
            Console.WriteLine();

            Console.WriteLine($"Locations: {city.VertexCount}");
            Console.WriteLine($"Streets: {streetCount}");
            Console.WriteLine($"Directed edges: {city.EdgeCount}");
            Console.WriteLine($"Packages: {packages.Count}");
            Console.WriteLine($"Starting location: {start}");

            Console.WriteLine(
                $"Cached sources: {shortestPaths.CachedSources}"
            );

            Console.WriteLine();
            Console.WriteLine("SHORTEST PATH TESTS");
            Console.WriteLine();

            PrintPath(shortestPaths, from, to);

            PrintPath(shortestPaths, to, from);

            PrintPath(shortestPaths, start, start);

            Console.WriteLine("----------------------------------------");
        }

        /// <summary>
        /// Prints the shortest distance and complete path.
        /// </summary>
        static void PrintPath(
            ShortestPaths shortestPaths,
            string from,
            string to)
        {
            Console.WriteLine($"From {from} to {to}:");

            if (!shortestPaths.IsReachable(from, to))
            {
                Console.WriteLine("Destination is unreachable.");
                Console.WriteLine();
                return;
            }

            double distance = shortestPaths.Distance(
                from,
                to
            );

            List<string> path = shortestPaths.PathBetween(
                from,
                to
            );

            Console.WriteLine(
                $"Distance: {distance:F0} meters"
            );

            Console.WriteLine(
                $"Path: {string.Join(" -> ", path)}"
            );

            Console.WriteLine();
        }

        /// <summary>
        /// Tests an unreachable destination in a directed graph.
        /// </summary>
        static void TestUnreachableVertex()
        {
            Console.WriteLine("UNREACHABLE VERTEX TEST");
            Console.WriteLine();

            Graph<string> graph =
                new Graph<string>(directed: true);

            graph.AddEdge("A", "B", 100);

            ShortestPaths shortestPaths =
                new ShortestPaths(graph);

            PrintPath(shortestPaths, "A", "B");

            PrintPath(shortestPaths, "B", "A");

            Console.WriteLine("----------------------------------------");
        }
    }
}
