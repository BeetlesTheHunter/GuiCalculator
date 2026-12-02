
namespace CalcCore.Validator;

public class InputValidator
{ 
    private string _operators = "+*/-";
    private string _validChar = "-/().0123456789";

    public Results<string[]> Validate(string[] tokens)
    {
        bool _isExpectingOperator = false;

        
        if(tokens.Length%2 == 0 || tokens.Length < 3)
        {
            return Results<string[]>.Bad("Incomplete Expression");
        }

        for(int i = 0; i < tokens.Length; i++)
        {
            
            if (_isExpectingOperator)
            {
                if(!IsOperator(tokens[i])) return Results<string[]>.Bad("Expecting Operator Got Number");
                _isExpectingOperator = false;
                continue;
            }

            if (!_isExpectingOperator)
            {
                if(IsOperator(tokens[i])) return Results<string[]>.Bad("Expecting Number Got Operator");
            }

            if (ContainsIllegalChar(tokens[i]))
            {
                return Results<string[]>.Bad("Expression Contains Illegal Characters");
            }

            if (ContainsMultipleDecimals(tokens[i]))
            {
                return Results<string[]>.Bad("Expression Contains Illegal Decimal Placements");
            }

            _isExpectingOperator = true;
            
            
            
        }
        return Results<string[]>.Ok(tokens);
    }

    private bool IsOperator(string token)
    {
        if(token.Length == 1 && _operators.Contains(token)) return true;
        return false;
    }

    private bool ContainsIllegalChar(string token)
    {
        for(int i = 0; i < token.Length; i++)
        {
            if (!_validChar.Contains(token[i]))
            {
                return true;
            }
        }
        return false;
    }

    private bool ContainsMultipleDecimals(string token)
    {
        
        int count = 0;

        
        for(int i = 0; i < token.Length; i++)
        {
            if (token[i] == '.')
            {
                count++;
            }
        }


        

        if(count == 1 && token.Length == 1)
        {
            return false;
        }

        if(count < 2)
        {
            return false;
        }

        Console.WriteLine(token);
        return true;

    }
    
}