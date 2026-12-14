
using System.Text.RegularExpressions;

namespace Day05
{
    public enum ButtonType
    {
        Number,
        Multiplication,
        Division,
        Replace,
        Octal,
        Backspace
    }

    public struct Button
    {
        public ButtonType Type;
        public int Value;
        public int Value2;

        public int Push(int input)
        {
            switch(Type)
            {
                case ButtonType.Number:
                    return (input * 10) + Value;
                case ButtonType.Multiplication:
                    return input * Value;
                case ButtonType.Division:
                    return input /= Value;
                case ButtonType.Replace:
                    return int.Parse(input.ToString().Replace(Value.ToString(), Value2.ToString()));
                case ButtonType.Octal:
                    return int.Parse(Convert.ToString(input, 8));
                case ButtonType.Backspace:
                    return input / 10;
                default:
                    throw new Exception("Invalid type.");
            }
        }
    }

    public class Day05_Part1 : ISolution
    {
        public static IEnumerable<Button> Parse(string input)
        {
            foreach(Match match in Regex.Matches(input, @"\[(\d+)\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Number,
                    Value = int.Parse(match.Groups[1].Value)
                };
            }

            foreach(Match match in Regex.Matches(input, @"\[\*(\d+)\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Multiplication,
                    Value = int.Parse(match.Groups[1].Value)
                };
            }

            foreach(Match match in Regex.Matches(input, @"\[/(\d+)\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Division,
                    Value = int.Parse(match.Groups[1].Value)
                };
            }

            foreach(Match match in Regex.Matches(input, @"\[(\d+)->(\d+)\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Replace,
                    Value = int.Parse(match.Groups[1].Value),
                    Value2 = int.Parse(match.Groups[2].Value)
                };
            }

            foreach(Match match in Regex.Matches(input, @"\[oct\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Octal
                };
            }

            foreach(Match match in Regex.Matches(input, @"\[bksp\]"))
            {
                yield return new Button
                {
                    Type = ButtonType.Backspace
                };
            }
        }

        public object? Solve(string input)
        {
            Button[] buttons = Parse(input).ToArray();
            HashSet<int> AllNumbers = new();
            for (int i = 0; i < buttons.Length; i++)
            {
                int v1 = buttons[i].Push(0);
                for (int j = 0; j < buttons.Length; j++)
                {
                    int v2 = buttons[j].Push(v1);
                    for (int k = 0; k < buttons.Length; k++)
                    {
                        int v3 = buttons[k].Push(v2);
                        AllNumbers.Add(v3);    
                    }
                }
            }

            return AllNumbers.Sum();
        }
    }

    public class Day05_Part2 : ISolution
    {
        public object? Solve(string input)
        {
            Button[] buttons = Day05_Part1.Parse(input).ToArray();
            HashSet<int> checked_numbers = new();
            HashSet<int> queued_numbers = new();

            queued_numbers.Add(0); // Start point

            while(queued_numbers.Count > 0)
            {
                // Get the next number and mark it as visited
                int n = queued_numbers.First();
                queued_numbers.Remove(n);
                checked_numbers.Add(n);

                // Press every button once to see what new numbers we can find
                foreach(var button in buttons)
                {
                    int result = button.Push(n);
                    if (result > 9999)
                    {
                        // only 4 digits maximum, anything greater is ignored
                        continue;
                    }
                    else if (!checked_numbers.Contains(result))
                    {
                        // If the number is not checked yet, add it to the queue of new numbers to check
                        // Since the queue is also a set, if we have already seen this number nothing will happen
                        queued_numbers.Add(result);
                    }
                    // else we have already checked this number, so we dont want to check it again
                }
            }
            
            // All possible numbers should have been found by now
            return checked_numbers.Sum();
        }
    }
}