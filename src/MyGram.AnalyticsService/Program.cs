using MyGram.Application.DTOs;
using MyGram.Application.Interfaces;
using MyGram.Application.Models;
using MyGram.Application.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IAnalyzer, LocalAnalysisService>();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
var app = builder.Build();
app.UseCors();
app.MapPost("/", (Request req, IAnalyzer analyzer) => {
    var res = analyzer.Analyze(req.posts, req.topN);
    return Results.Ok(res);
});
app.MapGet("/health", () => "OK");
app.Run();
record Request(List<PostDto> posts, int topN);
