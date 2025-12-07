namespace advent_of_code_20252;

public class day1part2
{
    private static int dailpointer = 50;
    private static int nulcounter = 0;
    private static string input = File.ReadAllText("day1input.txt");
    
    public int run()
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (string line in lines)
        {
            if (line[0] == 'L')
            {
               string number =  line.Remove(0, 1);
               turnleft(int.Parse(number));
            } else if (line[0] == 'R')
            {
                string number = line.Remove(0, 1);
                turnright(int.Parse(number));
            }
        }
        return nulcounter;
    }

    private void turnleft(int leftturns)
    {
        for (int i = 0; i < leftturns; i++)
        {
            dailpointer--;
            if (dailpointer == 0)
            {
                nulcounter++;
            }

            if (dailpointer < 0)
            {
                dailpointer = 99;
            }
        }
    }

    private void turnright(int rightturns)
        {
            for (int i = 0; i < rightturns; i++)
            {
                dailpointer++;
                if (dailpointer == 0)
                {
                    nulcounter++;
                }

                if (dailpointer > 99)
                {
                    dailpointer = 0;
                    nulcounter++;
                }
            }
        }

    }
