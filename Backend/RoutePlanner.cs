
using System;
using System.Collections.Generic;
using System.Linq;

namespace Backend
{
    /// <summary>
    /// Builds, improves and validates package delivery routes.
    /// </summary>
    public class RoutePlanner
    {
        private readonly List<Package> packages;
        private readonly Dictionary<int, Package> packageById;
        private readonly string start;
        private readonly ShortestPaths shortestPaths;

        private readonly Dictionary<(string, string), double>
            distanceCache = new();

        private const double Epsilon = 0.000001;
        private const int RestartCount = 100;
        private const int RandomSeed = 42;

        public double GreedyDistance { get; private set; }

        public double BestDistance { get; private set; }

        public RoutePlanner(
            Graph<string> city,
            IReadOnlyList<Package> packages,
            string start)
        {
            this.packages = packages.ToList();
            this.start = start;

            packageById = this.packages.ToDictionary(
                package => package.Id
            );

            shortestPaths = new ShortestPaths(city);

            shortestPaths.ValidateReachability(
                start,
                this.packages
            );

            BuildDistanceCache();
        }

        /// <summary>
        /// Stores distances between all relevant locations.
        /// </summary>
        private void BuildDistanceCache()
        {
            HashSet<string> locations =
                new HashSet<string>(StringComparer.Ordinal);

            locations.Add(start);

            foreach (Package package in packages)
            {
                locations.Add(package.Pickup);
                locations.Add(package.Delivery);
            }

            foreach (string from in locations)
            {
                foreach (string to in locations)
                {
                    distanceCache[(from, to)] =
                        shortestPaths.Distance(from, to);
                }
            }
        }

        /// <summary>
        /// Returns a previously calculated shortest distance.
        /// </summary>
        private double Distance(string from, string to)
        {
            return distanceCache[(from, to)];
        }

        /// <summary>
        /// Finds the best route among multiple heuristic solutions.
        /// </summary>
        public List<Stop> Plan()
        {
            // Build the initial nearest-neighbor route.
            List<Stop> greedyRoute = BuildGreedyRoute();

            GreedyDistance = TotalDistance(greedyRoute);

            List<Stop> bestRoute = ImproveRoute(greedyRoute);

            double bestCost = TotalDistance(bestRoute);

            Random random = new Random(RandomSeed);

            // Try different package insertion orders.
            for (int restart = 0;
                 restart < RestartCount;
                 restart++)
            {
                List<Package> order =
                    new List<Package>(packages);

                if (restart == 0)
                {
                    // Insert packages with longer trips first.
                    order = order
                        .OrderByDescending(package =>
                            Distance(
                                package.Pickup,
                                package.Delivery
                            ))
                        .ToList();
                }
                else
                {
                    Shuffle(order, random);
                }

                List<Stop> candidate =
                    BuildInsertionRoute(order);

                candidate = ImproveRoute(candidate);

                double candidateCost =
                    TotalDistance(candidate);

                if (IsValid(candidate) &&
                    candidateCost < bestCost - Epsilon)
                {
                    bestRoute = candidate;
                    bestCost = candidateCost;
                }
            }

            // Verify the final result.
            if (!IsValid(bestRoute))
            {
                throw new InvalidOperationException(
                    "The generated route is invalid."
                );
            }

            BestDistance = TotalDistance(bestRoute);

            return bestRoute;
        }

        /// <summary>
        /// Builds a route using the nearest valid task.
        /// </summary>
        public List<Stop> BuildGreedyRoute()
        {
            List<Stop> route = new List<Stop>();

            HashSet<int> picked = new HashSet<int>();
            HashSet<int> delivered = new HashSet<int>();

            string current = start;

            while (delivered.Count < packages.Count)
            {
                // Complete available tasks at the current location.
                CompleteLocalTasks(
                    current,
                    route,
                    picked,
                    delivered
                );

                if (delivered.Count == packages.Count)
                {
                    break;
                }

                string? nextLocation = null;

                double bestDistance =
                    double.PositiveInfinity;

                foreach (Package package in packages)
                {
                    string? candidate = null;

                    if (!picked.Contains(package.Id))
                    {
                        candidate = package.Pickup;
                    }
                    else if (!delivered.Contains(package.Id))
                    {
                        candidate = package.Delivery;
                    }

                    if (candidate == null)
                    {
                        continue;
                    }

                    double distance =
                        Distance(current, candidate);

                    if (distance < bestDistance - Epsilon)
                    {
                        bestDistance = distance;
                        nextLocation = candidate;
                    }
                }

                if (nextLocation == null)
                {
                    throw new InvalidOperationException(
                        "No reachable valid task was found."
                    );
                }

                current = nextLocation;
            }

            if (!IsValid(route))
            {
                throw new InvalidOperationException(
                    "The greedy route is invalid."
                );
            }

            return route;
        }

        /// <summary>
        /// Completes deliveries and pickups at one location.
        /// </summary>
        private void CompleteLocalTasks(
            string location,
            List<Stop> route,
            HashSet<int> picked,
            HashSet<int> delivered)
        {
            // Deliver packages that are already being carried.
            foreach (Package package in packages)
            {
                if (package.Delivery == location &&
                    picked.Contains(package.Id) &&
                    !delivered.Contains(package.Id))
                {
                    route.Add(
                        new Stop(
                            location,
                            StopKind.Delivery,
                            package.Id
                        )
                    );

                    delivered.Add(package.Id);
                }
            }

            // Pick up available packages.
            foreach (Package package in packages)
            {
                if (package.Pickup == location &&
                    !picked.Contains(package.Id))
                {
                    route.Add(
                        new Stop(
                            location,
                            StopKind.Pickup,
                            package.Id
                        )
                    );

                    picked.Add(package.Id);
                }
            }

            // Handle packages with identical pickup
            // and delivery locations.
            foreach (Package package in packages)
            {
                if (package.Delivery == location &&
                    picked.Contains(package.Id) &&
                    !delivered.Contains(package.Id))
                {
                    route.Add(
                        new Stop(
                            location,
                            StopKind.Delivery,
                            package.Id
                        )
                    );

                    delivered.Add(package.Id);
                }
            }
        }

        /// <summary>
        /// Builds a route by inserting packages one at a time.
        /// </summary>
        private List<Stop> BuildInsertionRoute(
            IEnumerable<Package> order)
        {
            List<Stop> route = new List<Stop>();

            foreach (Package package in order)
            {
                route = InsertPackage(route, package);
            }

            return route;
        }

        /// <summary>
        /// Inserts a pickup and delivery at the cheapest positions.
        /// </summary>
        private List<Stop> InsertPackage(
            List<Stop> route,
            Package package)
        {
            Stop pickup = new Stop(
                package.Pickup,
                StopKind.Pickup,
                package.Id
            );

            Stop delivery = new Stop(
                package.Delivery,
                StopKind.Delivery,
                package.Id
            );

            double bestIncrease = double.PositiveInfinity;

            int bestPickupIndex = 0;
            int bestDeliveryIndex = 1;

            // Test every possible pickup position.
            for (int pickupIndex = 0;
                 pickupIndex <= route.Count;
                 pickupIndex++)
            {
                double pickupIncrease =
                    InsertionIncrease(
                        route,
                        pickupIndex,
                        pickup
                    );

                List<Stop> withPickup =
                    new List<Stop>(route);

                withPickup.Insert(pickupIndex, pickup);

                // The delivery must appear after the pickup.
                for (int deliveryIndex = pickupIndex + 1;
                     deliveryIndex <= withPickup.Count;
                     deliveryIndex++)
                {
                    double deliveryIncrease =
                        InsertionIncrease(
                            withPickup,
                            deliveryIndex,
                            delivery
                        );

                    double totalIncrease =
                        pickupIncrease + deliveryIncrease;

                    if (totalIncrease < bestIncrease - Epsilon)
                    {
                        bestIncrease = totalIncrease;
                        bestPickupIndex = pickupIndex;
                        bestDeliveryIndex = deliveryIndex;
                    }
                }
            }

            List<Stop> result = new List<Stop>(route);

            result.Insert(bestPickupIndex, pickup);
            result.Insert(bestDeliveryIndex, delivery);

            return result;
        }

        /// <summary>
        /// Calculates the extra distance caused by inserting a stop.
        /// </summary>
        private double InsertionIncrease(
            List<Stop> route,
            int index,
            Stop stop)
        {
            string previous = index == 0
                ? start
                : route[index - 1].Location;

            double increase =
                Distance(previous, stop.Location);

            if (index < route.Count)
            {
                string next = route[index].Location;

                increase += Distance(stop.Location, next);
                increase -= Distance(previous, next);
            }

            return increase;
        }

        /// <summary>
        /// Improves a complete route using local search.
        /// </summary>
        private List<Stop> ImproveRoute(List<Stop> initialRoute)
        {
            List<Stop> route = new List<Stop>(initialRoute);

            bool improved;

            do
            {
                improved = false;

                double previousCost = TotalDistance(route);

                route = RelocatePackages(route);

                route = RelocateStops(route);

                if (TotalDistance(route) <
                    previousCost - Epsilon)
                {
                    improved = true;
                }

            } while (improved);

            return route;
        }

        /// <summary>
        /// Removes and reinserts complete packages.
        /// </summary>
        private List<Stop> RelocatePackages(List<Stop> route)
        {
            List<Stop> best = new List<Stop>(route);

            double bestCost = TotalDistance(best);

            foreach (Package package in packages)
            {
                List<Stop> reduced = best
                    .Where(stop => stop.PackageId != package.Id)
                    .ToList();

                List<Stop> candidate =
                    InsertPackage(reduced, package);

                double candidateCost =
                    TotalDistance(candidate);

                if (candidateCost < bestCost - Epsilon &&
                    IsValid(candidate))
                {
                    best = candidate;
                    bestCost = candidateCost;
                }
            }

            return best;
        }

        /// <summary>
        /// Moves individual stops to improve the route.
        /// </summary>
        private List<Stop> RelocateStops(List<Stop> route)
        {
            List<Stop> best = new List<Stop>(route);

            double bestCost = TotalDistance(best);

            for (int from = 0; from < best.Count; from++)
            {
                Stop movingStop = best[from];

                List<Stop> reduced = new List<Stop>(best);

                reduced.RemoveAt(from);

                for (int to = 0; to <= reduced.Count; to++)
                {
                    if (to == from)
                    {
                        continue;
                    }

                    List<Stop> candidate =
                        new List<Stop>(reduced);

                    candidate.Insert(to, movingStop);

                    double candidateCost =
                        TotalDistance(candidate);

                    if (candidateCost < bestCost - Epsilon &&
                        IsValid(candidate))
                    {
                        best = candidate;
                        bestCost = candidateCost;

                        // Restart the search after an improvement.
                        return best;
                    }
                }
            }

            return best;
        }

        /// <summary>
        /// Calculates the total distance of a route in meters.
        /// </summary>
        public double TotalDistance(List<Stop> route)
        {
            double total = 0;

            string current = start;

            foreach (Stop stop in route)
            {
                total += Distance(current, stop.Location);

                current = stop.Location;
            }

            return total;
        }

        /// <summary>
        /// Validates all package actions and their precedence.
        /// </summary>
        public bool IsValid(List<Stop> route)
        {
            if (route.Count != packages.Count * 2)
            {
                return false;
            }

            HashSet<int> picked = new HashSet<int>();
            HashSet<int> delivered = new HashSet<int>();

            string current = start;

            foreach (Stop stop in route)
            {
                // Reject unknown package IDs.
                if (!packageById.TryGetValue(
                        stop.PackageId,
                        out Package package))
                {
                    return false;
                }

                // Reject unreachable or unknown locations.
                if (!distanceCache.TryGetValue(
                        (current, stop.Location),
                        out double distance) ||
                    double.IsInfinity(distance))
                {
                    return false;
                }

                if (stop.Kind == StopKind.Pickup)
                {
                    if (stop.Location != package.Pickup ||
                        !picked.Add(stop.PackageId))
                    {
                        return false;
                    }
                }
                else if (stop.Kind == StopKind.Delivery)
                {
                    if (stop.Location != package.Delivery ||
                        !picked.Contains(stop.PackageId) ||
                        !delivered.Add(stop.PackageId))
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }

                current = stop.Location;
            }

            return picked.Count == packages.Count &&
                   delivered.Count == packages.Count;
        }

        /// <summary>
        /// Returns the shortest path between two locations.
        /// </summary>
        public List<string> PathBetween(
            string from,
            string to)
        {
            return shortestPaths.PathBetween(from, to);
        }

        /// <summary>
        /// Shuffles packages using the Fisher-Yates algorithm.
        /// </summary>
        private static void Shuffle(
            List<Package> items,
            Random random)
        {
            for (int index = items.Count - 1;
                 index > 0;
                 index--)
            {
                int other = random.Next(index + 1);

                (items[index], items[other]) =
                    (items[other], items[index]);
            }
        }
    }
}
