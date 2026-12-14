using Utils;

namespace Day04
{

    public class Day04_Part1 : ISolution
    {
        

        public object? Solve(string input)
        {
            return input.Split().Sum(SolvePart1);
        }

        /// <summary>
        /// Returns the number of printer instructions to print barcode
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static int SolvePart1(string barcode)
        {
            char?[] pattern = new char?[barcode.Length];
            for (int pattern_len = 1; pattern_len < barcode.Length; pattern_len++)
            {
                Array.Fill(pattern, null, 0, pattern_len);
                
                // Do pattern matching across the entire barcode
                bool matched = true;
                for (int start = 0; start < barcode.Length; start += pattern_len)
                {
                    for (int i = 0; i < Math.Min(pattern_len, barcode.Length - start); i++)
                    {
                        int barcode_idx = start + i;
                        if (barcode[barcode_idx] == '?')
                        {
                            // Wild barcode match anything, so it doesnt matter
                            continue;
                        }

                        // If we haven't established the pattern at this location yet, do that first
                        if (pattern[i] == null)
                        {
                            pattern[i] = barcode[barcode_idx];
                        }
                        // Otherwise, the pattern has to match
                        else if (pattern[i] != barcode[barcode_idx])
                        {
                            matched = false;
                            break;
                        }
                        
                        // else everything matched correctly
                    }

                    if (!matched)
                        break;
                }

                if (matched)
                {
                    return pattern_len;
                }
            }

            // Was unable to find something shorter, we have to print the entire barcode
            return barcode.Length;
        }
    }

    public class Day04_Part2 : ISolution
    {
        public object? Solve(string input)
        {
            return Day04_Part1.SolvePart1(string.Join("", input.Split()));
        }
    }
}