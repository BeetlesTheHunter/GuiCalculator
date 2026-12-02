using System;
using CalcCore.Evaluator;
using CalcCore.Tokenizer;
using CalcCore.Validator;


namespace CalcCore;

public class CalcCore
{
    private readonly InputTokenizer _tokenizer = new InputTokenizer();
    private readonly InputValidator _validator = new InputValidator();
    private readonly ExpressionEvaluator _evaluator = new ExpressionEvaluator();

    
    public Results<string> CalculateExpression(string expression)
    {
        Results<string> results = Results<string>.Bad("Failed to Calculate Expression");
        string[] tokens;

        Results<string[]> parsedExpression = ParseExpression(expression);
        if (!parsedExpression.IsOkay)
        {
            return parsedExpression.ToBad<string>();
        }

        tokens = parsedExpression.Value;

        results = _evaluator.EvaluateTokens(tokens);
        
        
        return results;
    }

    private Results<string[]> ParseExpression(string expression)
    {
        Results<string[]> results;
        string[] tokens = _tokenizer.Parse(expression);

        results = _validator.Validate(tokens);


        return results;
    }
}