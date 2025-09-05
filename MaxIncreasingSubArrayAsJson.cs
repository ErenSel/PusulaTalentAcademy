using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
public class MaxIncreasingSubArrayAsJson
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            JsonSerializer.Serialize(new List<int>());

        int curStart = 0, curSum = numbers[0];
        int bestStart = 0, bestEnd = 0, bestSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                curSum += numbers[i];
            }
            else
            {

                int curEnd = i - 1;
                int curLen = curEnd - curStart + 1;
                int bestLen = bestEnd - bestStart + 1;

                if (curSum > bestSum ||
                   (curSum == bestSum && (curLen > bestLen ||
                   (curLen == bestLen && curStart < bestStart))))
                {
                    bestStart = curStart;
                    bestEnd = curEnd;
                    bestSum = curSum;
                }


                curStart = i;
                curSum = numbers[i];
            }
        }


        {
            int curEnd = numbers.Count - 1;
            int curLen = curEnd - curStart + 1;
            int bestLen = bestEnd - bestStart + 1;

            if (curSum > bestSum ||
               (curSum == bestSum && (curLen > bestLen ||
               (curLen == bestLen && curStart < bestStart))))
            {
                bestStart = curStart;
                bestEnd = curEnd;
                bestSum = curSum;
            }
        }

        var result = numbers.GetRange(bestStart, bestEnd - bestStart + 1);
        return JsonSerializer.Serialize(result);
    }
}

