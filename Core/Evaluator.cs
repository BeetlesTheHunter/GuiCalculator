using System;

namespace CalcCore.Evaluator;

public class ExpressionEvaluator
{
    public Results<string> EvaluateTokens(string[] tokens)
    {
        
        
        for (int i = 1; i < tokens.Length;i += 2)
        {
            double solution = 0;

            if(tokens[i] == "+")
            {
                solution = Addition(double.Parse(tokens[i-1]),double.Parse(tokens[i+1]));
            }

            if(tokens[i] == "-")
            {
                solution = Subtraction(double.Parse(tokens[i-1]),double.Parse(tokens[i+1]));
            }

            if(tokens[i] == "*")
            {
                solution = Multiplication(double.Parse(tokens[i-1]),double.Parse(tokens[i+1]));
            }

            if(tokens[i] == "/")
            {
                if(tokens[i+1] == "0")  return Results<string>.Bad("Cannot Divide By Zero");
                solution = Division(double.Parse(tokens[i-1]),double.Parse(tokens[i+1]));
            }

            tokens[i+1] = solution.ToString();
            
        }

        return Results<string>.Ok(tokens[^1]);
    }

    private double Addition(double a, double b)
    {
        return a + b;
    }

    private double Subtraction(double a, double b)
    {
        return a - b;
    }

    private double Multiplication(double a, double b)
    {
        return a * b;
    }

    private double Division(double a, double b)
    {
        return a / b;
    }


}