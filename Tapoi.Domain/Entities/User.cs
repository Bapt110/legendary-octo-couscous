namespace Tapoi.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? StudyField { get; set; }
    public string? Bio { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<UserInterest> Interests { get; set; } = new List<UserInterest>();
    public ICollection<BookingRequest> SentRequests { get; set; } = new List<BookingRequest>();
    public ICollection<RecentSearch> RecentSearches { get; set; } = new List<RecentSearch>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

