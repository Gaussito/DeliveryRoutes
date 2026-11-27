
using System;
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
                TestCityFile("city.txt");

                Console.WriteLine();

                TestCityFile("city_mini.txt");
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
        /// Tests the city file loader.
        /// </summary>
        static void TestCityFile(string path)
        {
            Console.WriteLine($"Loading file: {path}");

            Graph<string> city = CityFile.Load(
                path,
                out int streetCount,
                out int oneWayCount,
                out int twoWayCount
            );

            Console.WriteLine("City loaded successfully.");
            Console.WriteLine();

            Console.WriteLine(
                $"Locations: {city.VertexCount}"
            );

            Console.WriteLine(
                $"Streets: {streetCount}"
            );

            Console.WriteLine(
                $"One-way streets: {oneWayCount}"
            );

            Console.WriteLine(
                $"Two-way streets: {twoWayCount}"
            );

            Console.WriteLine(
                $"Directed edges: {city.EdgeCount}"
            );

            Console.WriteLine("----------------------------------------");
        }
    }
}
