using MyGram.Application.DTOs;
using MyGram.Application.Models;
namespace MyGram.Application.Interfaces;
public interface IPostService
{
    Task<List<PostDto>> GetAllAsync();
    Task<PostDto> AddAsync(CreatePostDto dto);
}
public interface IAnalyzer
{
    AnalysisResult Analyze(IEnumerable<PostDto> posts, int topN = 10);
}
