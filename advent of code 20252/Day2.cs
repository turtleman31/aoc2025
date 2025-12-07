namespace advent_of_code_20252;

public class Day2
{
    private static long counter = 0;
    private static string input = File.ReadAllText("day2input.txt");

    public long Run()
    {
        var lines = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (string productIdRange in lines)
        {
            var ranges = productIdRange.Split('-', StringSplitOptions.RemoveEmptyEntries);
            for (long i = Int64.Parse(ranges[0]); i <= Int64.Parse(ranges[1]); i++)
            {
                string numby = i.ToString();
                if (numby.Length % 2 == 0)
                {
                    int half = numby.Length / 2;
                    string numby1 = numby.Substring(0, half);
                    string numby2 = numby.Substring(half, half);
                    if (int.Parse(numby1) == int.Parse(numby2))
                    {
                        Console.WriteLine(i);
                        counter += i;
                    }
                }
            }
        }
        return counter;
    }
    
}