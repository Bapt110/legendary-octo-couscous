namespace Tapoi.Domain.Entities;

public class RecentSearch
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Query { get; set; } = string.Empty;
    public string? Destination { get; set; }
    public string? SubLabel { get; set; }
    public DateTime SearchedAt { get; set; }
    public string? IconType { get; set; }
}

