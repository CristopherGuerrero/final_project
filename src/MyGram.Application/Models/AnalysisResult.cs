namespace MyGram.Application.Models;
public class AnalysisResult
{
    public Dictionary<string,int> WordFrequency { get; set; } = new();
    public List<int> DaysBetweenPosts { get; set; } = new();
    public int? SuggestedHour { get; set; }
}
