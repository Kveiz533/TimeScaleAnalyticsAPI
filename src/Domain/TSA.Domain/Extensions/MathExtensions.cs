namespace TSA.Domain.Extensions;

public static class MathExtensions
{
    public static double GetMedian(this IEnumerable<double> source)
    {
        var sortedSource = source.OrderBy(x => x).ToList();
        var count = sortedSource.Count;
        
        if (count == 0)
        {
            return 0;
        }

        if (count % 2 == 0)
            return (sortedSource[count / 2 - 1] + sortedSource[count / 2]) / 2;
        
        return sortedSource[count / 2];
    }
}