namespace Tapoi.Application.DTOs;

public class TripDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DepartureCity { get; set; } = string.Empty;
    public string ArrivalCity { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }
    public int AvailableSpots { get; set; }
    public int TotalSpots { get; set; }
    public string? ImageUrl { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsFavorite { get; set; }
    public UserProfileDto Organizer { get; set; } = null!;
    public List<ProgramItemDto> ProgramItems { get; set; } = new();
    public List<ReviewDto> Reviews { get; set; } = new();
}

