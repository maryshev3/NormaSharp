namespace NormaSharp.Analyze.Normality.Models;

public struct Range
{
    public double Start { get; init; }
    public double End { get; init; }
    public int CountValues { get; init; }
    public double Middle => (Start + End) / 2;

    public Range(
        double start,
        double end,
        int countValues)
    {
        Start = start;
        End = end;
        CountValues = countValues;
    }
}