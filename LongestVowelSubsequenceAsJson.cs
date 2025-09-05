using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
public class LongestVowelSubAsJson
{
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0) return "[]";

        var result = new List<object>(words.Count);
        const string vowels = "aeiouAEIOU";

        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word))
            {
                result.Add(new { word = word ?? "", sequence = "", length = 0 });
                continue;
            }

            int bestStart = 0, bestLen = 0;
            int curStart = 0, curLen = 0;

            for (int i = 0; i < word.Length; i++)
            {
                char c = word[i];
                if (vowels.IndexOf(c) >= 0)
                {
                    if (curLen == 0) curStart = i;
                    curLen++;

                    if (curLen > bestLen)
                    {
                        bestLen = curLen;
                        bestStart = curStart;
                    }
                }
                else
                {
                    curLen = 0;
                }
            }

            string seq = bestLen > 0 ? word.Substring(bestStart, bestLen) : "";
            result.Add(new { word, sequence = seq, length = bestLen });
        }

        return JsonSerializer.Serialize(result);
    }
}
