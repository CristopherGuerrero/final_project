using MyGram.Domain.Common;
namespace MyGram.Domain.Entities;
public class Post : ContentItem
{
    public string Caption { get; set; } = string.Empty;
    public string ImageBase64 { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Location { get; set; }
    public int Likes { get; set; } = 0;
    public Post(){}
    public Post(string caption, string imageBase64, DateTime date, string? location, int likes = 0)
    {
        Caption = caption;
        ImageBase64 = imageBase64;
        Date = date;
        Location = location;
        Likes = likes;
    }
}
