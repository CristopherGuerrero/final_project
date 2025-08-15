using System.Text.RegularExpressions;
using MyGram.Application.DTOs;
using MyGram.Application.Interfaces;
using MyGram.Application.Models;

namespace MyGram.Application.Services;
public class LocalAnalysisService : IAnalyzer
{
    private static readonly Regex Tokenizer = new Regex(@"\w+", RegexOptions.Compiled);
    private static readonly HashSet<string> Stop = new(new [] {"el","la","los","las","un","una","unos","unas","y","o","de","en","por","para","con","al","del","que","es","se","no","a","me","mi","mis","su","sus","te","tu","tus","lo","le","les","nos","os"});

    public AnalysisResult Analyze(IEnumerable<PostDto> posts, int topN = 10)
    {
        var list = posts.OrderBy(p=>p.Date).ToList();
        var result = new AnalysisResult();

        var text = string.Join(" ", list.Select(p => p.Caption?.ToLowerInvariant() ?? ""));
        var words = Tokenizer.Matches(text).Select(m=>m.Value).Where(w => w.Length>2 && !Stop.Contains(w));
        foreach (var w in words)
            result.WordFrequency[w] = result.WordFrequency.TryGetValue(w, out var c) ? c+1 : 1;
        result.WordFrequency = result.WordFrequency.OrderByDescending(kv => kv.Value).Take(topN).ToDictionary(kv => kv.Key, kv => kv.Value);

        for (int i=1; i<list.Count; i++)
        {
            var diff = (int)Math.Ceiling((list[i].Date - list[i-1].Date).TotalDays);
            if (diff >= 0) result.DaysBetweenPosts.Add(diff);
        }

        if (list.Count>0)
        {
            var avg = (int)Math.Round(list.Average(p => p.Date.Hour));
            result.SuggestedHour = Math.Clamp(avg, 0, 23);
        }

        return result;
    }
}
