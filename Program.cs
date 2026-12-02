using System;
using CalcCore;

class Program
{
    static void Main(string[] args)
    {
       CalcCore.CalcCore calcCore = new CalcCore.CalcCore();

        while (true)
        {
            Console.WriteLine("Please Input Expression");
            string? input = Console.ReadLine();

            if(input == null)
            {
                Console.WriteLine("Please Input Expression");
                continue;
            }

            if(input == "q")
            {
                break;
            }

            Results<string> results = calcCore.CalculateExpression(input);

            if (!results.IsOkay)
            {
                Console.WriteLine($"ERROR:{results.Message}");
            }
            else
            {
                Console.WriteLine(results.Value);
            }


        }

    }

    
}
