using Airline;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Graph graph = new Graph();

        graph.AddFlight(new Flight("Delhi", "Mumbai", 4000));
        graph.AddFlight(new Flight("Mumbai", "Bangalore", 3000));
        graph.AddFlight(new Flight("Delhi", "Bangalore", 8000));

        var (path, cost) = graph.FindCheapestRoute("Delhi", "Bangalore");

        if (path.Count == 0)
        {
            Console.WriteLine("No route found.");
        }
        else
        {
            Console.WriteLine("Cheapest Route: " + string.Join(" → ", path));
            Console.WriteLine("Total Cost: ₹" + cost);
        }
        Console.ReadLine();
    }
}
