namespace aoc;

public static class DayOne
{
    public static void RunPartOne()
    {
        int dialCurrent = 50;
        int leftPointingAtZero = 0;

        Console.WriteLine("Provide day one input:");
        var inputs = new List<string>();
        string line;
        while(!String.IsNullOrWhiteSpace(line=Console.ReadLine()))
        {
            inputs.Add(line);
        }

        foreach (var input in inputs)
        {
            if (input.StartsWith("L"))
            {
                var moveToLeft = int.Parse(input.Split('L')[1]);
                while (moveToLeft != 0)
                {
                    dialCurrent--;
                    
                    if (dialCurrent < 0)
                    {
                        dialCurrent = 99;
                    }
                    
                    moveToLeft--;
                }
            }
            else
            {
                var moveToRight = int.Parse(input.Split('R')[1]);
                while (moveToRight != 0)
                {
                    dialCurrent++;

                    if (dialCurrent == 100)
                    {
                        dialCurrent = 0;
                    }

                    moveToRight--;
                }
            }
            
            if (dialCurrent == 0)
            {
                leftPointingAtZero++;
            }
        }
        
        Console.WriteLine($"Password is {leftPointingAtZero}");
        Console.ReadLine();
    }
    
    public static void RunPartTwo()
    {
        int dialCurrent = 50;
        int leftPointingAtZero = 0;

        Console.WriteLine("Provide day one part2 input:");
        var inputs = new List<string>();
        string line;
        while(!String.IsNullOrWhiteSpace(line=Console.ReadLine()))
        {
            inputs.Add(line);
        }

        foreach (var input in inputs)
        {
            if (input.StartsWith("L"))
            {
                var moveToLeft = int.Parse(input.Split('L')[1]);
                while (moveToLeft != 0)
                {
                    dialCurrent--;
                    
                    if (dialCurrent < 0)
                    {
                        dialCurrent = 99;
                    }
                    
                    if (dialCurrent == 0)
                    {
                        leftPointingAtZero++;
                    }
                    
                    moveToLeft--;
                }
            }
            else
            {
                var moveToRight = int.Parse(input.Split('R')[1]);
                while (moveToRight != 0)
                {
                    dialCurrent++;

                    if (dialCurrent == 100)
                    {
                        dialCurrent = 0;
                    }
                    
                    if (dialCurrent == 0)
                    {
                        leftPointingAtZero++;
                    }

                    moveToRight--;
                }
            }
            
        }
        
        Console.WriteLine($"Password is {leftPointingAtZero}");
        Console.ReadLine();
    }
}