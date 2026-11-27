
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
                TestRoute(
                    "city_mini.txt",
                    "packages_mini.txt",
                    "A"
                );

                Console.WriteLine();

                TestRoute(
                    "city.txt",
                    "packages.txt",
                    "D"
                );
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
        /// Tests the route planner using the provided files.
        /// </summary>
        static void TestRoute(
            string cityPath,
            string packagePath,
            string start)
        {
            Console.WriteLine($"City file: {cityPath}");
            Console.WriteLine($"Package file: {packagePath}");
            Console.WriteLine($"Starting location: {start}");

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

            RoutePlanner planner = new RoutePlanner(
                city,
                packages,
                start
            );

            Console.WriteLine();
            Console.WriteLine("Calculating route...");

            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Stop> route = planner.Plan();

            stopwatch.Stop();

            double totalDistance =
                planner.TotalDistance(route);

            double improvement =
                planner.GreedyDistance > 0
                    ? (planner.GreedyDistance - totalDistance)
                        / planner.GreedyDistance * 100
                    : 0;

            Console.WriteLine();
            Console.WriteLine("ROUTE RESULTS");
            Console.WriteLine();

            Console.WriteLine($"Locations: {city.VertexCount}");
            Console.WriteLine($"Packages: {packages.Count}");
            Console.WriteLine($"Tasks: {route.Count}");

            Console.WriteLine(
                $"Valid route: {planner.IsValid(route)}"
            );

            Console.WriteLine(
                $"Greedy distance: " +
                $"{planner.GreedyDistance / 1000:F2} km"
            );

            Console.WriteLine(
                $"Optimized distance: " +
                $"{totalDistance / 1000:F2} km"
            );

            Console.WriteLine(
                $"Improvement: {improvement:F2}%"
            );

            Console.WriteLine(
                $"Execution time: " +
                $"{stopwatch.ElapsedMilliseconds} ms"
            );

            Console.WriteLine();
            Console.WriteLine("ROUTE ACTIONS");
            Console.WriteLine();

            int order = 1;

            foreach (Stop stop in route)
            {
                Console.WriteLine(
                    $"{order}. {stop.Location}: " +
                    $"{stop.Kind} package #{stop.PackageId}"
                );

                order++;
            }

            Console.WriteLine("----------------------------------------");
        }
    }
}
