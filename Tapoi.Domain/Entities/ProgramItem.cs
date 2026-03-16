namespace Tapoi.Domain.Entities;

public class ProgramItem
{
    public Guid Id { get; set; }
    public Guid TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    public string Icon { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

