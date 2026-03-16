namespace Tapoi.Domain.Entities;

public class Destination
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

