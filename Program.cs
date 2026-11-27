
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
                TestFiles("city.txt", "packages.txt", "D");

                Console.WriteLine();

                TestFiles(
                    "city_mini.txt",
                    "packages_mini.txt",
                    "A"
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
        /// Tests the city and package file loaders.
        /// </summary>
        static void TestFiles(
            string cityPath,
            string packagePath,
            string start)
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

            // Validate the starting location.
            if (!city.ContainsVertex(start))
            {
                throw new ArgumentException(
                    $"Invalid starting location: '{start}'."
                );
            }

            Console.WriteLine();
            Console.WriteLine("Files loaded successfully.");
            Console.WriteLine();

            Console.WriteLine($"Locations: {city.VertexCount}");
            Console.WriteLine($"Streets: {streetCount}");
            Console.WriteLine($"One-way streets: {oneWayCount}");
            Console.WriteLine($"Two-way streets: {twoWayCount}");
            Console.WriteLine($"Directed edges: {city.EdgeCount}");
            Console.WriteLine($"Packages: {packages.Count}");
            Console.WriteLine($"Tasks: {packages.Count * 2}");
            Console.WriteLine($"Starting location: {start}");

            Console.WriteLine();
            Console.WriteLine("PACKAGE LIST");
            Console.WriteLine();

            foreach (Package package in packages)
            {
                Console.WriteLine(
                    $"Package #{package.Id}: " +
                    $"Pickup = {package.Pickup}, " +
                    $"Delivery = {package.Delivery}"
                );
            }

            Console.WriteLine();
            Console.WriteLine("TASKS AT STARTING LOCATION");

            bool hasTasks = false;

            foreach (Package package in packages)
            {
                if (package.Pickup == start)
                {
                    Stop stop = new Stop(
                        start,
                        StopKind.Pickup,
                        package.Id
                    );

                    Console.WriteLine(
                        $"{stop.Location}: {stop.Kind} " +
                        $"package #{stop.PackageId}"
                    );

                    hasTasks = true;
                }
            }

            if (!hasTasks)
            {
                Console.WriteLine("No initial pickup tasks.");
            }

            Console.WriteLine("----------------------------------------");
        }
    }
}

