
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Backend;

namespace DeliveryRoutes
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine(
                "========================================"
            );

            Console.WriteLine(
                "        DELIVERY ROUTES SYSTEM"
            );

            Console.WriteLine(
                "========================================"
            );

            Console.WriteLine();

            try
            {
                string cityPath;
                string packagePath;
                string start;

                // Read input from command-line arguments.
                if (args.Length == 3)
                {
                    cityPath = args[0].Trim();
                    packagePath = args[1].Trim();
                    start = args[2].Trim();
                }
                // Request input interactively.
                else if (args.Length == 0)
                {
                    cityPath = ReadRequiredInput(
                        "Ruta del archivo de la ciudad: "
                    );

                    packagePath = ReadRequiredInput(
                        "Ruta del archivo de paquetes: "
                    );

                    start = ReadRequiredInput(
                        "Posición inicial: "
                    );
                }
                else
                {
                    PrintUsage();

                    return 1;
                }

                Console.WriteLine();

                // Load and validate the city graph.
                Graph<string> city = CityFile.Load(
                    cityPath,
                    out int streetCount,
                    out int oneWayCount,
                    out int twoWayCount
                );

                // Load and validate package tasks.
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

                // Initialize the route planner.
                RoutePlanner planner = new RoutePlanner(
                    city,
                    packages,
                    start
                );

                Console.WriteLine("Calculando ruta...");
                Console.WriteLine();

                Stopwatch stopwatch = Stopwatch.StartNew();

                // Generate the optimized route.
                List<Stop> route = planner.Plan();

                stopwatch.Stop();

                // Validate the final route.
                if (!planner.IsValid(route))
                {
                    throw new InvalidOperationException(
                        "The generated route is invalid."
                    );
                }

                // Print the complete route.
                RoutePrinter.Print(
                    city,
                    planner,
                    route,
                    start,
                    packages.Count,
                    streetCount,
                    oneWayCount
                );

                Console.WriteLine();

                // Print optimization statistics.
                PrintStatistics(
                    planner,
                    route,
                    stopwatch.ElapsedMilliseconds
                );

                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(
                    $"Error: {exception.Message}"
                );

                return 1;
            }
        }

        /// <summary>
        /// Reads a required value from the console.
        /// </summary>
        private static string ReadRequiredInput(
            string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException(
                        "Input was interrupted."
                    );
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine(
                    "El valor no puede estar vacío."
                );
            }
        }

        /// <summary>
        /// Prints the correct command-line usage.
        /// </summary>
        private static void PrintUsage()
        {
            Console.WriteLine(
                "Cantidad de argumentos incorrecta."
            );

            Console.WriteLine();

            Console.WriteLine("Uso:");

            Console.WriteLine(
                "dotnet run -- city.txt packages.txt D"
            );

            Console.WriteLine();

            Console.WriteLine("Ejemplo pequeño:");

            Console.WriteLine(
                "dotnet run -- city_mini.txt packages_mini.txt A"
            );

            Console.WriteLine();

            Console.WriteLine("Modo interactivo:");

            Console.WriteLine("dotnet run");
        }

        /// <summary>
        /// Prints the route optimization statistics.
        /// </summary>
        private static void PrintStatistics(
            RoutePlanner planner,
            List<Stop> route,
            long elapsedMilliseconds)
        {
            double greedyDistance = planner.GreedyDistance;

            double optimizedDistance =
                planner.TotalDistance(route);

            double improvement = greedyDistance > 0
                ? (greedyDistance - optimizedDistance)
                    / greedyDistance * 100
                : 0;

            double savedDistance =
                greedyDistance - optimizedDistance;

            Console.WriteLine(
                "========================================"
            );

            Console.WriteLine(
                "       ESTADÍSTICAS DE OPTIMIZACIÓN"
            );

            Console.WriteLine(
                "========================================"
            );

            Console.WriteLine(
                $"Ruta válida: " +
                $"{(planner.IsValid(route) ? "Sí" : "No")}"
            );

            Console.WriteLine(
                $"Acciones realizadas: {route.Count}"
            );

            Console.WriteLine(
                $"Distancia voraz: " +
                $"{FormatNumber(greedyDistance / 1000)} km"
            );

            Console.WriteLine(
                $"Distancia optimizada: " +
                $"{FormatNumber(optimizedDistance / 1000)} km"
            );

            Console.WriteLine(
                $"Distancia ahorrada: " +
                $"{FormatNumber(savedDistance / 1000)} km"
            );

            Console.WriteLine(
                $"Mejora: {FormatNumber(improvement)}%"
            );

            Console.WriteLine(
                $"Tiempo de optimización: " +
                $"{elapsedMilliseconds} ms"
            );

            Console.WriteLine(
                "========================================"
            );
        }

        /// <summary>
        /// Formats a number using two decimal places.
        /// </summary>
        private static string FormatNumber(double value)
        {
            return value.ToString(
                "F2",
                CultureInfo.InvariantCulture
            );
        }
    }
}
