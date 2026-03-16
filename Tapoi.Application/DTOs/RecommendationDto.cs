namespace Tapoi.Application.DTOs;

public class RecommendationDto
{
    public Guid Id { get; set; }
    public TripSummaryDto Trip { get; set; } = null!;
    public bool IsForYou { get; set; }
}

