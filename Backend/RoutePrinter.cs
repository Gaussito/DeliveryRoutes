
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Backend
{
    /// <summary>
    /// Formats and prints the complete delivery route.
    /// </summary>
    public static class RoutePrinter
    {
        private const double Epsilon = 0.000001;

        /// <summary>
        /// Prints the route grouped by consecutive locations.
        /// </summary>
        public static void Print(
            Graph<string> city,
            RoutePlanner planner,
            List<Stop> route,
            string start,
            int packageCount,
            int streetCount,
            int oneWayCount)
        {
            // Validate the route before printing.
            if (!planner.IsValid(route))
            {
                throw new InvalidOperationException(
                    "Cannot print an invalid route."
                );
            }

            Console.WriteLine($"Posición inicial: {start}");

            Console.WriteLine(
                $"Paquetes: {packageCount}   " +
                $"Ubicaciones: {city.VertexCount}   " +
                $"Calles: {streetCount} " +
                $"({oneWayCount} de un solo sentido)"
            );

            Console.WriteLine();

            string current = start;

            double totalDistance = 0;

            int stopNumber = 1;
            int index = 0;

            HashSet<int> picked = new HashSet<int>();

            while (index < route.Count)
            {
                string destination = route[index].Location;

                List<Stop> localStops = new List<Stop>();

                // Group consecutive actions at the same location.
                while (index < route.Count &&
                       route[index].Location == destination)
                {
                    localStops.Add(route[index]);

                    index++;
                }

                List<string> path = planner.PathBetween(
                    current,
                    destination
                );

                // Calculate the actual distance of the path.
                double segmentDistance = CalculatePathDistance(
                    city,
                    path
                );

                totalDistance += segmentDistance;

                string actions = FormatActions(
                    localStops,
                    picked
                );

                // Print a stop without movement.
                if (current == destination)
                {
                    Console.WriteLine(
                        $"{stopNumber}. En {destination} " +
                        $"(0 m): {actions}."
                    );
                }
                else
                {
                    string meters = segmentDistance.ToString(
                        "0.########",
                        CultureInfo.InvariantCulture
                    );

                    Console.WriteLine(
                        $"{stopNumber}. Ir de {current} " +
                        $"a {destination} ({meters} m): " +
                        $"{actions}."
                    );

                    Console.WriteLine(
                        $"   Camino: {string.Join(" -> ", path)}"
                    );
                }

                Console.WriteLine();

                current = destination;

                stopNumber++;
            }

            // Verify that the printed segments match the route cost.
            double expectedDistance =
                planner.TotalDistance(route);

            if (Math.Abs(totalDistance - expectedDistance) >
                Epsilon)
            {
                throw new InvalidOperationException(
                    "Printed distance does not match route distance."
                );
            }
// Display the distance verification.
Console.WriteLine("Verificación de distancias:");

Console.WriteLine(
    $"Suma de los tramos: {totalDistance:F0} m"
);

Console.WriteLine(
    $"Distancia del planificador: {expectedDistance:F0} m"
);

Console.WriteLine(
    $"Diferencia: " +
    $"{Math.Abs(totalDistance - expectedDistance):F0} m"
);

Console.WriteLine("Verificación correcta.");

Console.WriteLine();
            Console.WriteLine(
                "Todos los paquetes fueron recogidos y entregados."
            );

            string kilometers = (totalDistance / 1000).ToString(
                "F2",
                CultureInfo.InvariantCulture
            );

            Console.WriteLine(
                $"Recorrido total: {kilometers} km"
            );
        }

        /// <summary>
        /// Calculates the distance using actual graph edges.
        /// </summary>
        private static double CalculatePathDistance(
            Graph<string> city,
            List<string> path)
        {
            if (path.Count == 0)
            {
                throw new InvalidOperationException(
                    "The path is unreachable."
                );
            }

            double total = 0;

            for (int index = 0;
                 index < path.Count - 1;
                 index++)
            {
                string from = path[index];
                string to = path[index + 1];

                double weight = double.PositiveInfinity;

                foreach (Edge<string> edge in city.GetEdges(from))
                {
                    if (edge.To == to && edge.Weight < weight)
                    {
                        weight = edge.Weight;
                    }
                }

                if (double.IsPositiveInfinity(weight))
                {
                    throw new InvalidOperationException(
                        $"Invalid path segment: {from} -> {to}."
                    );
                }

                total += weight;
            }

            return total;
        }

        /// <summary>
        /// Formats actions while preserving package precedence.
        /// </summary>
        private static string FormatActions(
            List<Stop> stops,
            HashSet<int> picked)
        {
            List<int> deliveries = new List<int>();
            List<int> pickups = new List<int>();
            List<int> localDeliveries = new List<int>();

            // Identify deliveries that are already available.
            foreach (Stop stop in stops)
            {
                if (stop.Kind == StopKind.Delivery)
                {
                    if (picked.Contains(stop.PackageId))
                    {
                        deliveries.Add(stop.PackageId);
                    }
                    else
                    {
                        localDeliveries.Add(stop.PackageId);
                    }
                }
                else
                {
                    pickups.Add(stop.PackageId);
                }
            }

            List<string> actions = new List<string>();

            // Print available deliveries first.
            if (deliveries.Count > 0)
            {
                actions.Add(
                    FormatPackageGroup("entregar", deliveries)
                );
            }

            // Register and print pickups.
            if (pickups.Count > 0)
            {
                foreach (int packageId in pickups)
                {
                    picked.Add(packageId);
                }

                actions.Add(
                    FormatPackageGroup("recoger", pickups)
                );
            }

            // Handle packages picked up and delivered
            // during the same visit.
            if (localDeliveries.Count > 0)
            {
                actions.Add(
                    FormatPackageGroup(
                        "entregar",
                        localDeliveries
                    )
                );
            }

            return JoinWithAnd(actions);
        }

        /// <summary>
        /// Formats one or multiple package IDs.
        /// </summary>
        private static string FormatPackageGroup(
            string action,
            List<int> packageIds)
        {
            packageIds.Sort();

            string packageWord = packageIds.Count == 1
                ? "paquete"
                : "paquetes";

            List<string> identifiers = packageIds
                .Select(id => id.ToString())
                .ToList();

            return $"{action} {packageWord} " +
                   JoinWithAnd(identifiers);
        }

        /// <summary>
        /// Joins text using commas and the Spanish conjunction.
        /// </summary>
        private static string JoinWithAnd(
            List<string> items)
        {
            if (items.Count == 0)
            {
                return string.Empty;
            }

            if (items.Count == 1)
            {
                return items[0];
            }

            return string.Join(
                ", ",
                items.Take(items.Count - 1)
            ) + " y " + items[items.Count - 1];
        }
    }
}
