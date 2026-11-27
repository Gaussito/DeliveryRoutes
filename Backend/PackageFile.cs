
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Backend
{
    /// <summary>
    /// Loads and validates package tasks from a text file.
    /// </summary>
    public static class PackageFile
    {
        /// <summary>
        /// Stores package information during file processing.
        /// </summary>
        private sealed class PackageData
        {
            public string? Pickup { get; set; }

            public string? Delivery { get; set; }

            public int FirstLine { get; set; }
        }

        /// <summary>
        /// Loads package tasks and groups them by package ID.
        /// </summary>
        public static List<Package> Load(
            string path,
            Graph<string> city)
        {
            // Validate file existence.
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    $"Package file not found: {path}", path
                );
            }

            // Store package information by ID.
            Dictionary<int, PackageData> packageData =
                new Dictionary<int, PackageData>();

            int lineNumber = 0;

            foreach (string rawLine in File.ReadLines(path))
            {
                lineNumber++;

                string line = rawLine.Trim();

                // Ignore empty lines and comments.
                if (string.IsNullOrWhiteSpace(line) ||
                    line.StartsWith("#"))
                {
                    continue;
                }

                // Split the line into three fields.
                string[] fields = line.Split(',');

                if (fields.Length != 3)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Expected three comma-separated fields."
                    );
                }

                string location = fields[0].Trim();
                string action = fields[1].Trim();
                string packageIdText = fields[2].Trim();

                // Validate the location against the city graph.
                if (!city.ContainsVertex(location))
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        $"Unknown location: '{location}'."
                    );
                }

                // Validate the action.
                bool isPickup = action.Equals(
                    "Pickup",
                    StringComparison.OrdinalIgnoreCase
                );

                bool isDelivery = action.Equals(
                    "Delivery",
                    StringComparison.OrdinalIgnoreCase
                );

                if (!isPickup && !isDelivery)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Action must be Pickup or Delivery."
                    );
                }

                // Validate the package ID.
                if (!int.TryParse(
                        packageIdText,
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out int packageId) ||
                    packageId <= 0)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Package ID must be a positive integer."
                    );
                }

                // Create a new entry if the package
                // has not been registered yet.
                if (!packageData.TryGetValue(
                        packageId,
                        out var data))
                {
                    data = new PackageData
                    {
                        FirstLine = lineNumber
                    };

                    packageData.Add(packageId, data);
                }

                // Register the pickup location.
                if (isPickup)
                {
                    if (data.Pickup != null)
                    {
                        throw CreateError(
                            path,
                            lineNumber,
                            $"Duplicate pickup for package {packageId}."
                        );
                    }

                    data.Pickup = location;
                }
                else
                {
                    // Register the delivery location.
                    if (data.Delivery != null)
                    {
                        throw CreateError(
                            path,
                            lineNumber,
                            $"Duplicate delivery for package {packageId}."
                        );
                    }

                    data.Delivery = location;
                }
            }

            // Reject an empty package file.
            if (packageData.Count == 0)
            {
                throw new FormatException(
                    $"{path}: No package tasks were found."
                );
            }

            List<Package> packages = new List<Package>();

            // Validate that every package is complete.
            foreach (var entry in packageData)
            {
                int packageId = entry.Key;
                PackageData data = entry.Value;

                if (data.Pickup == null)
                {
                    throw CreateError(
                        path,
                        data.FirstLine,
                        $"Missing pickup for package {packageId}."
                    );
                }

                if (data.Delivery == null)
                {
                    throw CreateError(
                        path,
                        data.FirstLine,
                        $"Missing delivery for package {packageId}."
                    );
                }

                packages.Add(
                    new Package(
                        packageId,
                        data.Pickup,
                        data.Delivery
                    )
                );
            }

            // Sort packages by ID for consistent processing.
            packages.Sort(
                (first, second) =>
                    first.Id.CompareTo(second.Id)
            );

            return packages;
        }

        /// <summary>
        /// Creates a descriptive file validation error.
        /// </summary>
        private static FormatException CreateError(
            string path,
            int lineNumber,
            string message)
        {
            return new FormatException(
                $"{path} - Line {lineNumber}: {message}"
            );
        }
    }
}
