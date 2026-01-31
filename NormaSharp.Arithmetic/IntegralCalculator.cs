namespace NormaSharp.Arithmetic;

/// <summary>
/// Class to calculate integrals, and some popular expressions.
/// </summary>
public class IntegralCalculator
{
    public IntegralCalculator()
    {
        
    }

    /// <summary>
    /// Current delta, that used to calculate definite integral by Riemann sum method;
    /// Default value is 0.01.
    /// </summary>
    public double DefiniteIntegralDelta
    {
        get => _definiteIntegralDelta;
    }

    private double _definiteIntegralDelta = 0.01;
    
    /// <summary>
    /// Calculate definite integral by method of Riemann sum.
    /// </summary>
    /// <param name="functionXY">Function, that calculate value by argument.</param>
    /// <param name="startPoint">The lower limit of definite integral.</param>
    /// <param name="endPoint">The upper limit of definite integral.</param>
    /// <returns>Value of integral.</returns>
    public double DefiniteIntegral(
        Func<double, double> functionXY,
        double startPoint,
        double endPoint)
    {
        if (endPoint == startPoint)
        {
            return 0;
        }

        if (endPoint < startPoint)
        {
            return -DefiniteIntegral(
                functionXY,
                startPoint: endPoint,
                endPoint: startPoint);
        }
        
        double currentRiemannSum = 0;
        
        
    }
}