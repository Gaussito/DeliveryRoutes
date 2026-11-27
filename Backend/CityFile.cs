
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Backend
{
    /// <summary>
    /// Loads and validates a city map from a text file.
    /// </summary>
    public static class CityFile
    {
        /// <summary>
        /// Loads a directed weighted graph and returns street statistics.
        /// </summary>
        public static Graph<string> Load(
            string path,
            out int streetCount,
            out int oneWayCount,
            out int twoWayCount)
        {
            streetCount = 0;
            oneWayCount = 0;
            twoWayCount = 0;

            // Validate file existence.
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    $"City file not found: {path}", path
                );
            }

            // Create a directed weighted graph.
            Graph<string> city = new Graph<string>(
                directed: true
            );

            // Store streets to detect duplicates.
            HashSet<(string, string)> registeredStreets =
                new HashSet<(string, string)>();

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

                // Split the line into four fields.
                string[] fields = line.Split(',');

                if (fields.Length != 4)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Expected four comma-separated fields."
                    );
                }

                string from = fields[0].Trim();
                string to = fields[1].Trim();
                string distanceText = fields[2].Trim();
                string direction = fields[3].Trim();

                // Validate location names.
                if (!IsValidLocation(from) ||
                    !IsValidLocation(to))
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Invalid location name."
                    );
                }

                // Validate street distance.
                if (!double.TryParse(
                        distanceText,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double distance) ||
                    double.IsNaN(distance) ||
                    double.IsInfinity(distance) ||
                    distance <= 0)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Distance must be a finite positive number."
                    );
                }

                // Validate street direction.
                bool isOneWay = direction.Equals(
                    "OneWay",
                    StringComparison.OrdinalIgnoreCase
                );

                bool isTwoWay = direction.Equals(
                    "TwoWay",
                    StringComparison.OrdinalIgnoreCase
                );

                if (!isOneWay && !isTwoWay)
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        "Direction must be OneWay or TwoWay."
                    );
                }

                // Normalize street endpoints to detect
                // duplicates regardless of their direction.
                (string, string) streetKey =
                    string.CompareOrdinal(from, to) <= 0
                        ? (from, to)
                        : (to, from);

                if (!registeredStreets.Add(streetKey))
                {
                    throw CreateError(
                        path,
                        lineNumber,
                        $"Duplicate street: {from}, {to}."
                    );
                }

                // Add the forward edge.
                city.AddEdge(from, to, distance);

                if (isTwoWay)
                {
                    // Add the reverse edge.
                    city.AddEdge(to, from, distance);
                    twoWayCount++;
                }
                else
                {
                    oneWayCount++;
                }

                streetCount++;
            }

            // Reject an empty city map.
            if (streetCount == 0)
            {
                throw new FormatException(
                    $"{path}: The city map contains no streets."
                );
            }

            return city;
        }

        /// <summary>
        /// Validates an Excel-style uppercase location name.
        /// </summary>
        private static bool IsValidLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return false;
            }

            foreach (char character in location)
            {
                if (character < 'A' || character > 'Z')
                {
                    return false;
                }
            }

            return true;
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
