using MyGram.Application.Interfaces;
using MyGram.Application.Abstractions;
using MyGram.Application.DTOs;
using MyGram.Domain.Entities;

namespace MyGram.Application.Services;
public class PostService : IPostService
{
    private readonly IUnitOfWork _uow;
    public PostService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<PostDto>> GetAllAsync()
    {
        var list = await _uow.Posts.GetAllAsync();
        return list.Select(p => new PostDto(p.Id, p.Caption, p.ImageBase64, p.Date, p.Location, p.Likes)).ToList();
    }

    public async Task<PostDto> AddAsync(CreatePostDto dto)
    {
        var entity = new Post(dto.Caption, dto.ImageBase64, dto.Date, dto.Location ?? "Ubicación Desconocida", new Random().Next(50, 550));
        var added = await _uow.Posts.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return new PostDto(added.Id, added.Caption, added.ImageBase64, added.Date, added.Location, added.Likes);
    }
}
