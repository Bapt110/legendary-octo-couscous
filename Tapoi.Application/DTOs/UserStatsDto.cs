namespace Tapoi.Application.DTOs;

public class UserStatsDto
{
    public Guid UserId { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

