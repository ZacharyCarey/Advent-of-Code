namespace Day02
{
    public enum Waypoint
    {
        Red = 0,
        Orange = 1,
        Yellow = 2,
        Green = 3,
        Blue = 4,
        Violet = 5
    }

    public class Robot
    {
        Waypoint Position = Waypoint.Red;

        /// <summary>
        /// Moves the robot to the waypoint and returns how far it had to travel.
        /// </summary>
        /// <param name="waypoint"></param>
        /// <returns></returns>
        public int MoveTo(Waypoint waypoint)
        {
            int distance;
            if ((int)waypoint <= (int)Position)
            {
                distance = 6 - ((int)Position - (int)waypoint);
            } else
            {
                distance = (int)waypoint - (int)Position;
            }
            Position = waypoint;
            return distance;
        }
    }

    public class Day02_Part1 : ISolution
    {
        static Waypoint CharacterToWaypoint(char c)
        {
            switch(c)
            {
                case 'r': return Waypoint.Red;
                case 'o': return Waypoint.Orange;
                case 'y': return Waypoint.Yellow;
                case 'g': return Waypoint.Green;
                case 'b': return Waypoint.Blue;
                case 'v': return Waypoint.Violet;
                default:
                    throw new Exception("Invalid waypoint.");
            }    
        }

        public static IEnumerable<Waypoint> ParseInput(string input)
        {
            return input.Select(CharacterToWaypoint);
        }

        public object? Solve(string input)
        {
            Robot robot = new();
            return ParseInput(input).Select(robot.MoveTo).Sum();
        }
    }

    public class Day02_Part2 : ISolution
    {
        public object? Solve(string input)
        {
            int[] Counts = new int[6];
            foreach(var waypoint in Day02_Part1.ParseInput(input))
            {
                Counts[(int)waypoint]++;
            }

            int distance = 6 * Counts[(int)Waypoint.Red];
            Robot robot = new();
            Waypoint[] reverseWaypoints = [Waypoint.Violet, Waypoint.Blue, Waypoint.Green, Waypoint.Yellow, Waypoint.Orange];
            foreach(Waypoint waypoint in reverseWaypoints)
            {
                int count = Counts[(int)waypoint];
                if (count == 0)
                    continue; // Nothing to do

                distance += robot.MoveTo(waypoint) // Distance to make the first jump
                            + 6 * (count - 1); // Distance for all subsequent sumbs
            }

            return distance;
        }
    }
}