namespace Tapoi.Application.DTOs;

public class DestinationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? ImageUrl { get; set; }
}

