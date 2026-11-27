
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

            // Create a directed weighted graph.
            Graph<string> city = new Graph<string>(directed: true);

            // Add two-way streets.
            city.AddEdge("A", "AL", 140);
            city.AddEdge("AL", "A", 140);

            city.AddEdge("A", "AO", 370);
            city.AddEdge("AO", "A", 370);

            // Add a one-way street.
            city.AddEdge("BC", "A", 260);

            Console.WriteLine("GRAPH TEST");
            Console.WriteLine();

            Console.WriteLine($"Vertices: {city.VertexCount}");
            Console.WriteLine($"Edges: {city.EdgeCount}");

            Console.WriteLine();
            Console.WriteLine("Adjacency list:");
            city.PrintGraph();

            Console.WriteLine();
            Console.WriteLine("Validation tests:");

            Console.WriteLine(
                $"Vertex A exists: {city.ContainsVertex("A")}"
            );

            Console.WriteLine(
                $"Vertex ZZ exists: {city.ContainsVertex("ZZ")}"
            );

            Console.WriteLine(
                $"Edge BC -> A exists: {city.ContainsEdge("BC", "A")}"
            );

            Console.WriteLine(
                $"Edge A -> BC exists: {city.ContainsEdge("A", "BC")}"
            );
        }
    }
}
