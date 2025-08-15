using MyGram.Application.Abstractions;
using MyGram.Infrastructure.Data;

namespace MyGram.Infrastructure.UnitOfWork;
public class UnitOfWork : IUnitOfWork
{
    public IPostRepository Posts { get; }
    private readonly AppDbContext _db;
    public UnitOfWork(IPostRepository posts, AppDbContext db)
    {
        Posts = posts;
        _db = db;
    }
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
    public ValueTask DisposeAsync() => _db.DisposeAsync();
}
