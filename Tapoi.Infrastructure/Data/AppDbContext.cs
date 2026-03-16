using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;

namespace Tapoi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<ProgramItem> ProgramItems => Set<ProgramItem>();
    public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<RecentSearch> RecentSearches => Set<RecentSearch>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<UserInterest> UserInterests => Set<UserInterest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}