using Microsoft.EntityFrameworkCore;
using MyGram.Application.Abstractions;
using MyGram.Domain.Entities;
using MyGram.Infrastructure.Data;

namespace MyGram.Infrastructure.Repositories;
public class PostRepository : IPostRepository
{
    private readonly AppDbContext _db;
    public PostRepository(AppDbContext db) => _db = db;

    public async Task<List<Post>> GetAllAsync() =>
        await _db.Posts.OrderBy(p => p.Date).ToListAsync();

    public async Task<Post> AddAsync(Post entity)
    {
        _db.Posts.Add(entity);
        await Task.CompletedTask;
        return entity;
    }
}
