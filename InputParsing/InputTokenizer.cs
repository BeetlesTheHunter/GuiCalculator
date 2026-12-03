using System;

namespace CalcCore.Tokenizer;

public class InputTokenizer
{
    public string[] Parse(string expression)
    {
        string operators = "+-*/ ";
        string input = expression;
        List<string> elements = new List<string>(); 

        bool isLookingForOperator = false;

        for(int i = 0; i < input.Length;)
        {
            string value = input[i].ToString();
            
            bool nextIsNumber = true;
            bool isLookingForNumber = false;

            if (operators.Contains(value) && isLookingForOperator)
            {
                isLookingForNumber = true;
            }


            do
            {
                i++;

                if (isLookingForNumber)
                {
                    if(value is " ")break;
                    elements.Add(value);
                    break;
                }


                if (i < input.Length && !operators.Contains(input[i]))
                {
                    value += input[i];
                }
                else
                {
                    nextIsNumber = false;

                    elements.Add(value);
                }

                
                
            }while (nextIsNumber);

            isLookingForOperator = !isLookingForOperator;
            
        }

        return elements.ToArray() ;

    }
}