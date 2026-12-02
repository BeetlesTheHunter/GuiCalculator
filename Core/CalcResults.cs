
namespace CalcCore;

public struct Results<T>
{
    public readonly T Value;
    public readonly bool IsOkay;
    public readonly string Message;

    private Results(bool ok, string message = "", T value = default!)
    {
        IsOkay = ok;
        Message = message;
        Value = value;
    }

    public static Results<T> Bad(string message) =>  new Results<T>(ok:false, message:message);

    public static Results<T> Ok(T value) => new Results<T>(ok:true, value:value);
    
    public Results<TNew> ToBad<TNew>() => Results<TNew>.Bad(Message);
        
    

   
}