namespace NormaSharp.CodeWrappers;

public static class BoolWrappers
{
    public static void ExecuteIfTrue(
        this bool condition,
        Action action)
    {
        if (condition)
        {
            action();
        }
    }
    
    public static void ExecuteIfTrue<T>(
        this bool condition,
        Action<T> action,
        T argument)
    {
        if (condition)
        {
            action(argument);
        }
    }
    
    public static T? ExecuteIfTrue<T>(
        this bool condition,
        Func<T> function)
    {
        if (condition)
        {
            return function();
        }

        return default(T?);
    }
    
    public static TOut? ExecuteIfTrue<TIn, TOut>(
        this bool condition,
        Func<TIn, TOut> function,
        TIn argument)
    {
        if (condition)
        {
            return function(argument);
        }

        return default(TOut?);
    }
}