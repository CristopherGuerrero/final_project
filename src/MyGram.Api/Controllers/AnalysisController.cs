using Microsoft.AspNetCore.Mvc;
using MyGram.Application.Interfaces;
using MyGram.Application.Models;

namespace MyGram.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IAnalyzer _analyzer;
    private readonly IPostService _posts;
    public AnalysisController(IAnalyzer analyzer, IPostService posts) { _analyzer = analyzer; _posts = posts; }

    [HttpGet]
    public async Task<ActionResult<AnalysisResult>> AnalyzeAll()
    {
        var all = await _posts.GetAllAsync();
        var res = _analyzer.Analyze(all);
        return Ok(res);
    }
}
