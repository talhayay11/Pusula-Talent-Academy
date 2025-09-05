using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class LongestVowelSubsequenceAsJson
{
    public static string Execute(List<string> words)
    {
        if (words == null || !words.Any())
        {
            return "[]";
        }

        var results = new List<object>();
        var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

        foreach (var word in words)
        {
            string longestVowelSequence = "";
            string currentVowelSequence = "";

            if (string.IsNullOrEmpty(word))
            {
                 results.Add(new { word = word, sequence = "", length = 0 });
                 continue;
            }

            foreach (char c in word)
            {
                if (vowels.Contains(c))
                {
                    currentVowelSequence += c;
                }
                else
                {
                    if (currentVowelSequence.Length > longestVowelSequence.Length)
                    {
                        longestVowelSequence = currentVowelSequence;
                    }
                    currentVowelSequence = "";
                }
            }

            if (currentVowelSequence.Length > longestVowelSequence.Length)
            {
                longestVowelSequence = currentVowelSequence;
            }

            results.Add(new
            {
                word = word,
                sequence = longestVowelSequence,
                length = longestVowelSequence.Length
            });
        }
        
        return JsonSerializer.Serialize(results);
    }
}