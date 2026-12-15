using Utils;

namespace Day03
{

    public class Day03_Part1 : ISolution
    {
        public static int FindSquares(Map<bool> map, int x1, int y1)
        {
            int count = 0;

            // Find top right corners, stopping if the distance would cause the bottom corners to go off the map
            int maxDist = map.Height - y1 - 1;
            for (int x = x1 + 1; x < Math.Min(map.Width, x1 + maxDist + 1); x++)
            {
                if (map[x, y1])
                {
                    // Now that we have 2 corners, we can check if the entire square exits
                    int dist = x - x1;
                    if (map[x1, y1 + dist] && map[x, y1 + dist])
                        count++;
                }
            }

            return count;
        }

        public object? Solve(string input)
        {
            var map = Map<bool>.FromBooleanInput(input);
            int squares = 0;
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    if (map[x, y])
                        squares += FindSquares(map, x, y);
                }
            }
            return squares;
        }
    }

    public class Day03_Part2 : ISolution
    {
        public static int FindSquares(Map<bool> map, int x1, int y1)
        {
            int count = 0;

            // Find top right corners, up to 90 degree rotation
            for (int y = y1; y < map.Height; y++)
            {
                for (int x = x1 + 1; x < map.Width; x++)
                {
                    if (map[x, y])
                    {
                        // Now that we have 2 corners, we can check if the entire square exits
                        int dx = x - x1;
                        int dy = y - y1;

                        bool bottom_left = map[x1 - dy, y1 + dx];
                        bool bottom_right = map[(x1 - dy) + dx, (y1 + dx) + dy];

                        if (bottom_left && bottom_right)
                            count++;
                    }
                }
            }

            return count;
        }

        public object? Solve(string input)
        {
            var map = Map<bool>.FromBooleanInput(input);
            int squares = 0;
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    if (map[x, y])
                        squares += FindSquares(map, x, y);
                }
            }
            return squares;
        }
    }
}