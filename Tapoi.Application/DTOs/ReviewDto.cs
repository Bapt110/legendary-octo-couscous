namespace Tapoi.Application.DTOs;

public class ReviewDto
{
    public Guid Id { get; set; }
    public string ReviewerUsername { get; set; } = string.Empty;
    public string? ReviewerImageUrl { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

