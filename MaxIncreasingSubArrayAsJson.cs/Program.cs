using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return "[]";

        List<int> current = new List<int>();
        List<int> best = new List<int>();
        int bestSum = int.MinValue;

        current.Add(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                current.Add(numbers[i]);
            }
            else
            {
                int currentSum = current.Sum();
                if (currentSum > bestSum)
                {
                    bestSum = currentSum;
                    best = new List<int>(current);
                }
                current.Clear();
                current.Add(numbers[i]);
            }
        }

        // Son alt diziyi de kontrol et
        int lastSum = current.Sum();
        if (lastSum > bestSum)
        {
            best = new List<int>(current);
        }

        // JSON formatında döndür
        return JsonSerializer.Serialize(best);
    }

    static void Main(string[] args)
    {
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int> { 1, 2, 3, 1, 2 }));   // [1,2,3]
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int> { 2, 5, 4, 3, 2, 1 })); // [2,5]
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int> { 1, 2, 2, 3 }));       // [2,3]
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int> { 1, 3, 5, 4, 7, 8, 2 })); // [4,7,8]
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>())); // []
    }
}
