using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using MyGram.Application.Abstractions;
using MyGram.Application.Interfaces;
using MyGram.Application.Services;
using MyGram.Infrastructure.Data;
using MyGram.Infrastructure.Repositories;
using MyGram.Infrastructure.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// DB (SQLite)
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "mygram.db");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));

// DI
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPostService, PostService>();

// Analyzer: remoto si ANALYTICS_URL; si no, local
var analyticsUrl = Environment.GetEnvironmentVariable("ANALYTICS_URL");
if (!string.IsNullOrWhiteSpace(analyticsUrl))
{
    builder.Services.AddHttpClient("analytics", c => c.BaseAddress = new Uri(analyticsUrl));
    builder.Services.AddSingleton<IAnalyzer>(sp => new RemoteAnalyzer(sp.GetRequiredService<IHttpClientFactory>().CreateClient("analytics")));
}
else
{
    builder.Services.AddSingleton<IAnalyzer, LocalAnalysisService>();
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
var app = builder.Build();

// Ensure DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
app.UseStaticFiles();
app.MapControllers();
app.MapGet("/health", () => "OK");
app.MapFallbackToFile("/index.html");
app.Run();

// Implementación del analizador remoto
public class RemoteAnalyzer : IAnalyzer
{
    private readonly HttpClient _client;
    public RemoteAnalyzer(HttpClient client) => _client = client;
    public MyGram.Application.Models.AnalysisResult Analyze(IEnumerable<MyGram.Application.DTOs.PostDto> posts, int topN = 10)
    {
        var req = new { posts = posts, topN = topN };
        var resp = _client.PostAsJsonAsync("", req).GetAwaiter().GetResult();
        resp.EnsureSuccessStatusCode();
        var res = resp.Content.ReadFromJsonAsync<MyGram.Application.Models.AnalysisResult>().GetAwaiter().GetResult();
        return res ?? new MyGram.Application.Models.AnalysisResult();
    }
}
