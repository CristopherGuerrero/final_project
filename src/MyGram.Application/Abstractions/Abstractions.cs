using MyGram.Domain.Entities;
namespace MyGram.Application.Abstractions;
public interface IPostRepository
{
    Task<List<Post>> GetAllAsync();
    Task<Post> AddAsync(Post entity);
}
public interface IUnitOfWork : IAsyncDisposable
{
    IPostRepository Posts { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
