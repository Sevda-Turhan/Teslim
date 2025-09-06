using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return "[]";

        HashSet<char> vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
        var results = new List<object>();

        foreach (var word in words)
        {
            string bestSeq = "";
            string currentSeq = "";

            foreach (char c in word.ToLower())
            {
                if (vowels.Contains(c))
                {
                    currentSeq += c;
                    if (currentSeq.Length > bestSeq.Length)
                        bestSeq = currentSeq;
                }
                else
                {
                    currentSeq = "";
                }
            }

            results.Add(new
            {
                word = word,
                sequence = bestSeq,
                length = bestSeq.Length
            });
        }

        return JsonSerializer.Serialize(results);
    }

    static void Main(string[] args)
    {
        Console.WriteLine(LongestVowelSubsequenceAsJson(new List<string> { "aeiou", "bcd", "aaa" }));
        // [{"word":"aeiou","sequence":"aeiou","length":5},{"word":"bcd","sequence":"","length":0},{"word":"aaa","sequence":"aaa","length":3}]

        Console.WriteLine(LongestVowelSubsequenceAsJson(new List<string> { "miscellaneous", "queue", "sky", "cooperative" }));
        // [{"word":"miscellaneous","sequence":"eou","length":3},{"word":"queue","sequence":"ueue","length":4},{"word":"sky","sequence":"","length":0},{"word":"cooperative","sequence":"oo","length":2}]

        Console.WriteLine(LongestVowelSubsequenceAsJson(new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" }));
        // [{"word":"sequential","sequence":"ue","length":2},{"word":"beautifully","sequence":"eau","length":3},{"word":"rhythms","sequence":"","length":0},{"word":"encyclopaedia","sequence":"ae","length":2}]

        Console.WriteLine(LongestVowelSubsequenceAsJson(new List<string> { "algorithm", "education", "idea", "strength" }));
        // [{"word":"algorithm","sequence":"a","length":1},{"word":"education","sequence":"io","length":2},{"word":"idea","sequence":"ea","length":2},{"word":"strength","sequence":"e","length":1}]

        Console.WriteLine(LongestVowelSubsequenceAsJson(new List<string>())); // []
    }
}
