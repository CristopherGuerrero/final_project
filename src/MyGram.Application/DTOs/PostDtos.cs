namespace MyGram.Application.DTOs;
public record PostDto(Guid Id, string Caption, string ImageBase64, DateTime Date, string? Location, int Likes);
public record CreatePostDto(string Caption, string ImageBase64, DateTime Date, string? Location);
