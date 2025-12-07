namespace advent_of_code_20252;

public class Day2Part2
{
    private static string input = File.ReadAllText("day2input.txt");
    private long counter = 0;

    public long Run()
    {
        var lines = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (string productIdRange in lines)
        {
            var ranges = productIdRange.Split('-', StringSplitOptions.RemoveEmptyEntries);
            for (long i = Int64.Parse(ranges[0]); i <= Int64.Parse(ranges[1]); i++)
            {
                string numby = i.ToString();

                bool isInvalid = IsRepeatedPattern(numby);
                if (isInvalid)
                {
                    Console.WriteLine(i);
                    counter += i;
                }
            }
        }
        return counter;
    }

    private static bool IsRepeatedPattern(string s)
    {
        int len = s.Length;
        for (int partLen = 1; partLen <= len / 2; partLen++)
        {
            if (len % partLen != 0) continue; 

            string part = s.Substring(0, partLen);
            bool ok = true;
            for (int pos = partLen; pos < len; pos += partLen)
            {
                if (!s.Substring(pos, partLen).Equals(part))
                {
                    ok = false;
                    break;
                }
            }
            if (ok) return true;
        }
        return false;
    }

}