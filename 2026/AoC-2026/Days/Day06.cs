//#define EXAMPLE

using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using Utils;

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

    /// <summary>
    /// Represents a ring of wires with the depth and width (size of the ring).
    /// When finding a ring, the order is unknown so rotating and flipping is required to orient correctly.
    /// </summary>
    public class WireRing : IEnumerable<int>
    {
        int[] Lights;
        HashSet<int> AllNodes; // Used for quick-access to "contains"
        public readonly int Depth; // Middle starts from zero, counts outwards
        public readonly int Size;

        /// <summary>
        /// Extracts the outer-ring of the connects, disconnecting them afterwards.
        /// It expects the "ringSize" number of nodes to be found, otherwise an error will be thrown.
        /// </summary>
        /// <param name="ringSize"></param>
        /// <param name="connections"></param>
        public WireRing(int ringSize, WireConnections connections)
        {
            if (ringSize == 1)
            {
                Size = 1;
                Depth = 0;
                int node = connections.First();
                AllNodes = new() { node };
                Lights = [ node ];
                connections.DeleteNode(node);
                Debug.Assert(connections.NumberOfNodes == 0, "Not all nodes were removed.");
                return;
            }

            Size = ringSize;
            Depth = (ringSize - 1) / 2;

            AllNodes = new();
            Lights = new int[(ringSize - 1) * 4];

            // Find the corners
            var corners = connections.WithConnectionCount(2).ToList();
            Debug.Assert(corners.Count == 4, "Failed to find corners.");

            // Start tracing the edge around
            int corner = corners.First();
            int index = 0;
            for (int i = 0; i < 4; i++)
            {
                // Place corner in ring
                Lights[index++] = corner;
                AllNodes.Add(corner);

                // Pick any direction of edge to travel, so long as the edge hasnt already been traveled
                int trace = connections[corner].First(x => !AllNodes.Contains(x));
                Lights[index++] = trace;
                AllNodes.Add(trace);

                // Travel along the edge until a different corner is found
                while (true)
                {
                    trace = connections[trace].First(x => x != corner && (!AllNodes.Contains(x) || corners.Contains(x)) && connections.ConnectionCount(x) <= 3);
                    if (corners.Contains(trace))
                    {
                        corner = trace;
                        break;
                    }
                    Lights[index++] = trace;
                    AllNodes.Add(trace);
                }
            }

            Debug.Assert(AllNodes.Count == (ringSize - 1) * 4, "Did not find enough edges.");

            // After everything is found, remove all from map
            connections.DeleteNode(AllNodes);
        }

        public bool Contains(int x) => AllNodes.Contains(x);
        public int this[int index] => Lights[index];

        public IEnumerator<int> GetEnumerator()
        {
            return ((IEnumerable<int>)this.Lights.GetEnumerator()).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Place(Map<int> map)
        {
            int largestRingSize = map.Width;
            int largestDepth = (largestRingSize - 1) / 2;
            int x0 = largestDepth - this.Depth; // position from the top-left corner of the map to the top-left corner of the ring
            int x1 = x0 + this.Size - 1;

            // Doing it the lazy way because I can
            int index = 0;
            for (int i = 0; i < this.Size; i++)
            {
                // Top row
                map[x0 + i, x0] = this.Lights[index++];
            }
            for (int i = 1; i < this.Size; i++)
            {
                // Right column
                map[x1, x0 + i] = this.Lights[index++];
            }
            for (int i = 1; i < this.Size; i++)
            {
                // Bottom row
                map[x1 - i, x1] = this.Lights[index++];
            }
            for (int i = 1; i < this.Size - 1; i++)
            {
                // Left column
                map[x0, x1 - i] = this.Lights[index++];
            }
        }

        // Rotates counter-clockwise i times
        public void Rotate(int i)
        {
            if (i == 0)
                return;
            int[] newLights = new int[this.Lights.Length];
            int len = (this.Size - 1) * i;
            Array.Copy(this.Lights, len, newLights, 0, newLights.Length - len);
            Array.Copy(this.Lights, 0, newLights, newLights.Length - len, len);
            this.Lights = newLights;
        }

        public void Reverse()
        {
            // Reverse the direction, but keep the top row the same
            int[] newLights = new int[this.Lights.Length];
            for (int i = 0; i < this.Lights.Length; i++)
            {
                int reverseIndex = newLights.Length - i - 1; // Normal index to reverse
                int offsetReverseIndex = (reverseIndex + this.Size) % newLights.Length; // offset to keep top middle the same value
                newLights[offsetReverseIndex] = this.Lights[i];
            }
            this.Lights = newLights;
        }

        public int Top => MiddleEdge(0);
        public int Right => MiddleEdge(1);
        public int Bottom => MiddleEdge(2);
        public int Left => MiddleEdge(3);
        /// <summary>
        /// 0 for top, 1 for right, 2 for down, etc
        /// </summary>
        /// <param name="edge"></param>
        /// <returns></returns>
        public int MiddleEdge(int edge)
        {
            return this.Lights[(this.Size - 1) * edge + (this.Size / 2)];
        }
    }

    public class Day06_Part1 : ISolution
    {
        public object? Solve(string input)
        {
            var connections = new WireConnections(input);
            foreach(var ringSize in RingSizes(connections.NumberOfNodes))
            {
                // Will parse the outer ring and remove them from the connections
                var ring = new WireRing(ringSize, connections);
                if (ring.Depth == 0)
                    return ring[0];
            }
            
            throw new Exception("Failed to find the middle");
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

    public class Day06_Part2 : ISolution
    {
#if EXAMPLE
        Point[] Lights = [
            new Point(11, 20),
            new Point(10, 22),
            new Point(12, 20)
        ];
        const int TargetID = 7;
#else
        Point[] Lights = [
            new Point(47, 30),
            new Point(29, 59),
            new Point(56, 35)
        ];
        const int TargetID = 2026;
#endif

        public object? Solve(string input)
        {
            Map<int>? map = null;
            var connections = new WireConnections(input);
            var allConnections = new WireConnections(input); // Yes I know I'm parsing the input twice, sue me.
            WireRing lastRing = null!;
            foreach(var ringSize in Day06_Part1.RingSizes(connections.NumberOfNodes))
            {
                // Will parse the outer ring and remove them from the connections
                var ring = new WireRing(ringSize, connections);
                if (map == null)
                {
                    // Create a new map with the largest size
                    // Since this is the first ring, orientation doesnt matter
                    map = new Map<int>(ring.Size, ring.Size, -1, -1);
                    ring.Place(map);
                } else
                {
                    if (ring.Depth == 0)
                    {
                        // Center always matches!
                        map[map.Width / 2, map.Height / 2] = ring[0];
                    } else
                    {
                        // Align this ring with the previous.
                        // Start with the rotation
                        var prevTopConnections = allConnections[lastRing.Top];
                        for (int i = 0; i <= 4; i++)
                        {
                            if (i == 4)
                                throw new Exception("Failed to find correct rotation."); // Sanity check
                            int middle = ring.MiddleEdge(i);
                            if (prevTopConnections.Contains(middle))
                            {
                                ring.Rotate(i);
                                break;
                            }
                        }

                        // Now check if we need to reverse the order
                        var prevRightConnections = allConnections[lastRing.Right];
                        if (!prevRightConnections.Contains(ring.Right))
                        {
                            ring.Reverse();
                            Debug.Assert(prevRightConnections.Contains(ring.Right), "Reversing did not correctly align the rings!");
                        }

                        // Rings should now be fully aligned, add to the map
                        ring.Place(map);
                    }
                }
                lastRing = ring;
            }

            // All rings should be placed
            //map.Print();

            // Now try and match up the coordinates
            // Start by finding every transform that aligns a single light correctly
            MapTransformer<int>? validTransform = null;
            foreach(var transform in AlignID(map, 1, Lights[0]))
            {
                // Now simply check if the other two are correct
                //transform.Print();
                //Console.WriteLine();
                if (transform[Lights[1]] == 2 && transform[Lights[2]] == 3)
                {
                    //transform.Print();
                    validTransform = transform;
                    break;
                }
            }

            Debug.Assert(validTransform != null, "Could not find a valid transformation.");

            // Now simply return the coordinates for ID 7
            Point coords = FindId(validTransform.Value, TargetID);
            return $"{coords.X},{coords.Y}";
        }

        /// <summary>
        /// Find all possible transformations where the given ID is at the desired location
        /// </summary>
        static IEnumerable<MapTransformer<int>> AlignID (Map<int> map, int id, Point target)
        {
            MapTransformer<int> transform;
            Point p;
            for (int rot = 0; rot < 4; rot++)
            {
                // Note: flipx + flipy is jut a 180 rotation, so its pointless to test those together

                // Rotation only
                transform = new MapTransformer<int>(map)
                {
                    Rotation = rot
                };
                p = FindId(transform, id);
                transform.Offset = new Point(target.X - p.X, target.Y - p.Y);
                yield return transform;

                // Flip x
                transform = new MapTransformer<int>(map)
                {
                    Rotation = rot,
                    FlipX = true
                };
                p = FindId(transform, id);
                transform.Offset = new Point(target.X - p.X, target.Y - p.Y);
                yield return transform;

                // Flip y
                transform = new MapTransformer<int>(map)
                {
                    Rotation = rot,
                    FlipY = true
                };
                p = FindId(transform, id);
                transform.Offset = new Point(target.X - p.X, target.Y - p.Y);
                yield return transform;
            }
        }

        static Point FindId(IMap<int> map, int id)
        {
            int x, y;
            if (!map.Find(id, out x, out y))
                throw new Exception("Failed to find ID");
            return new Point(x, y);
        }
    }
}