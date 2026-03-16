namespace Tapoi.Domain.Entities;

public class UserInterest
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

