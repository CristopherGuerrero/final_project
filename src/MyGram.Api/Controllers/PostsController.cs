using Microsoft.AspNetCore.Mvc;
using MyGram.Application.DTOs;
using MyGram.Application.Interfaces;

namespace MyGram.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _svc;
    public PostsController(IPostService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<PostDto>>> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<PostDto>> Add([FromBody] CreatePostDto dto) => Ok(await _svc.AddAsync(dto));
}
