
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Day06
{
    public class WireConnections
    {
        Dictionary<int, HashSet<int>> connections = new();

        public int NumberOfNodes => connections.Count;

        public WireConnections(string input)
        {
            foreach(string line in input.Split())
            {
                int split = line.IndexOf('-');
                int left = int.Parse(line[0..split]);
                IEnumerable<int> rightValues = line[(split+1)..].Split(',').Select(int.Parse);
                HashSet<int> leftList;
                if (!connections.TryGetValue(left, out leftList))
                {
                    leftList = new();
                    connections[left] = leftList;
                }

                foreach(int right in rightValues)
                {
                    HashSet<int> rightList;
                    if (!connections.TryGetValue(right, out rightList))
                    {
                        rightList = new();
                        connections[right] = rightList;
                    }

                    leftList.Add(right);
                    rightList.Add(left);
                }
            }    
        }

        public void DeleteNode(int id)
        {
            connections.Remove(id);
            foreach(var list in connections.Values)
            {
                list.Remove(id);
            }
        }

        public void DeleteNode(IEnumerable<int> ids)
        {
            foreach(var id in ids)
                DeleteNode(id);
        }

        public int First()
        {
            return connections.First().Key;
        }

        /// <summary>
        /// Returns every node that as n number of connections
        /// </summary>
        /// <param name="numConnections"></param>
        /// <returns></returns>
        public IEnumerable<int> WithConnectionCount(int numConnections)
        {
            return connections.Where(x => x.Value.Count == numConnections).Select(x => x.Key);
        }

        public IEnumerable<int> WithConnectionCount(int numConnections, int connectedTo)
        {
            return connections.Where(x => x.Value.Count == numConnections && x.Value.Contains(connectedTo)).Select(x => x.Key);
        }

        public int ConnectionCount(int id) => connections[id].Count;

        public ReadOnlySet<int> this[int id] => connections[id].AsReadOnly();
    }

    public class Day06_Part1 : ISolution
    {
        public object? Solve(string input)
        {
            var connections = new WireConnections(input);
    
            foreach(var ringSize in RingSizes(connections.NumberOfNodes).Where(x => x > 1))
            {
                // Find the corners
                var corners = connections.WithConnectionCount(2).ToList();
                Debug.Assert(corners.Count == 4, "Failed to find corners.");

                // Start tracing the edge around
                int corner = corners.First();
                HashSet<int> edges = new();
                for (int i = 0; i < 4; i++)
                {
                    // Pick a direction of edge to travel, so long as the edge hasnt already been traveled
                    int trace = connections[corner].First(x => !edges.Contains(x));
                    edges.Add(trace);

                    // Travel along the edge until a different corner is found
                    while (true)
                    {
                        trace = connections[trace].First(x => x != corner && !edges.Contains(x) && connections.ConnectionCount(x) <= 3);
                        if (corners.Contains(trace))
                        {
                            corner = trace;
                            break;
                        }
                        edges.Add(trace);
                    }
                }

                Debug.Assert(edges.Count == (ringSize - 2) * 4, "Did not find enough edges.");

                // After everything is found, remove all from map
                connections.DeleteNode(corners);
                connections.DeleteNode(edges);
            }

            Debug.Assert(connections.NumberOfNodes == 1, "Soemthing went very wrong.");

            return connections.First();
        }

        public static IEnumerable<int> RingSizes(int nElements)
        {
            Stack<int> sizes = new();
            int nextSize = 1;
            while (nElements > 0)
            {
                int size = Math.Max((nextSize - 1) * 4, 1);
                Debug.Assert(nElements >= size);
                nElements -= size;
                sizes.Push(nextSize);
                nextSize += 2;
            }
            return sizes;
        }
    }
}