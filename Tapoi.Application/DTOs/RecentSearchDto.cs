namespace Tapoi.Application.DTOs;

public class RecentSearchDto
{
    public Guid Id { get; set; }
    public string Query { get; set; } = string.Empty;
    public string? Destination { get; set; }
    public string? SubLabel { get; set; }
    public string? IconType { get; set; }
    public DateTime SearchedAt { get; set; }
}

