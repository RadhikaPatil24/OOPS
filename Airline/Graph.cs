using Airline;
using System;
using System.Collections.Generic;

public class Graph
{
    private Dictionary<string, List<Flight>> adjacencyList;

    public Graph()
    {
        adjacencyList = new Dictionary<string, List<Flight>>();
    }

    public void AddFlight(Flight flight)
    {
        // Defensive check to avoid null keys
        if (string.IsNullOrEmpty(flight.Source) || string.IsNullOrEmpty(flight.Destination))
            throw new ArgumentException("Source and destination cannot be null or empty.");

        if (!adjacencyList.ContainsKey(flight.Source))
            adjacencyList[flight.Source] = new List<Flight>();

        adjacencyList[flight.Source].Add(flight);
    }

    public (List<string> path, int cost) FindCheapestRoute(string start, string end)
    {
        var costDict = new Dictionary<string, int>();
        var parentMap = new Dictionary<string, string>();
        var visited = new HashSet<string>();
        var priorityQueue = new PriorityQueue<string, int>();

        foreach (var city in adjacencyList.Keys)
            costDict[city] = int.MaxValue;

        costDict[start] = 0;
        priorityQueue.Enqueue(start, 0);

        while (priorityQueue.Count > 0)
        {
            var currentCity = priorityQueue.Dequeue();

            if (visited.Contains(currentCity))
                continue;

            visited.Add(currentCity);

            if (!adjacencyList.ContainsKey(currentCity))
                continue;

            foreach (var flight in adjacencyList[currentCity])
            {
                int newCost = costDict[currentCity] + flight.Cost;

                if (newCost < costDict.GetValueOrDefault(flight.Destination, int.MaxValue))
                {
                    costDict[flight.Destination] = newCost;
                    parentMap[flight.Destination] = currentCity;
                    priorityQueue.Enqueue(flight.Destination, newCost);
                }
            }
        }

        var path = new List<string>();
        string current = end;

        while (current != null && parentMap.ContainsKey(current))
        {
            path.Insert(0, current);
            current = parentMap[current];
        }

        if (current == start)
            path.Insert(0, start);
        else
            return (new List<string>(), -1); // No path found

        return (path, costDict[end]);
    }
}
