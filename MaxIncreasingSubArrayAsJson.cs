using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class MaxIncreasingSubArrayAsJson
{
    public static string Execute(List<int> numbers)
    {
        if (numbers == null || !numbers.Any())
        {
            return "[]";
        }

        List<int> maxSubarray = new List<int>();
        List<int> currentSubarray = new List<int>();
        long maxSum = long.MinValue;

        foreach (int number in numbers)
        {
            if (!currentSubarray.Any() || number > currentSubarray.Last())
            {
                currentSubarray.Add(number);
            }
            else
            {
                long currentSum = currentSubarray.Sum(x => (long)x);
                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                    maxSubarray = new List<int>(currentSubarray);
                }
                currentSubarray = new List<int> { number };
            }
        }

        long lastCurrentSum = currentSubarray.Sum(x => (long)x);
        if (lastCurrentSum > maxSum)
        {
            maxSubarray = new List<int>(currentSubarray);
        }

        return JsonSerializer.Serialize(maxSubarray);
    }
}