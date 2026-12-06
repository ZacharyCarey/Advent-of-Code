namespace Day01
{
    public class Day01_Part1 : ISolution
    {
        public static IEnumerable<int> ParseInput(string input)
        {
            return input.Split().Select(int.Parse);
        }

        public object? Solve(string input)
        {
            Dictionary<int, int> Counts = new();
            foreach (var n in ParseInput(input))
            {
                if (Counts.TryGetValue(n, out int total))
                {
                    total++;
                    Counts[n] = total;
                } else
                {
                    Counts[n] = 1;
                }
            }

            IEnumerable<int> top3 = Counts.OrderByDescending(x => x.Value).Select(x => x.Key).Take(3);
            return top3.Aggregate((a,b) => a * b);
        }
    }

    public class Day01_Part2 : ISolution
    {
        public object? Solve(string input)
        {
            Dictionary<int, int> Counts = new();
            foreach (var n in Day01_Part1.ParseInput(input))
            {
                if (Counts.TryGetValue(n, out int total))
                {
                    total++;
                    Counts[n] = total;
                } else
                {
                    Counts[n] = 1;
                }
            }

            IEnumerable<int> least3 = Counts.OrderBy(x => x.Value).Select(x => x.Key).Take(3);
            return least3.Aggregate((a,b) => a * b);
        }
    }
}