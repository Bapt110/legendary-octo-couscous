using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Enums;

namespace Tapoi.Infrastructure.Data;

public static class AppDbContextSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Don't seed if data already exists
        if (await context.Users.AnyAsync())
            return;

        // ── Users ──
        var userTheo = new User
        {
            Id = Guid.Parse("a1b2c3d4-0001-0000-0000-000000000001"),
            Username = "ThéoDLV",
            Email = "theo.delavesga@edu.fr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Théodort de la Vesga",
            Age = 28,
            ProfilePictureUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=200",
            StudyField = "Étudiant en médecine",
            Bio = "Passionné de voyages et de nouvelles cultures 🌍",
            IsVerified = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow
        };

        var userAntoine = new User
        {
            Id = Guid.Parse("a1b2c3d4-0002-0000-0000-000000000002"),
            Username = "AntoineBl",
            Email = "antoine.blanc@edu.fr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Antoine Blanc",
            Age = 24,
            ProfilePictureUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=200",
            StudyField = "Étudiant en informatique",
            Bio = "Développeur le jour, voyageur la nuit ✈️",
            IsVerified = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-4),
            UpdatedAt = DateTime.UtcNow
        };

        var userEmma = new User
        {
            Id = Guid.Parse("a1b2c3d4-0003-0000-0000-000000000003"),
            Username = "EmmaRt",
            Email = "emma.robert@edu.fr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Emma Robert",
            Age = 22,
            ProfilePictureUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=200",
            StudyField = "Étudiante en design",
            Bio = "Artiste en herbe, toujours à la recherche d'inspiration 🎨",
            IsVerified = false,
            CreatedAt = DateTime.UtcNow.AddMonths(-3),
            UpdatedAt = DateTime.UtcNow
        };

        var userLucas = new User
        {
            Id = Guid.Parse("a1b2c3d4-0004-0000-0000-000000000004"),
            Username = "LucasMrn",
            Email = "lucas.morin@edu.fr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Lucas Morin",
            Age = 25,
            ProfilePictureUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=200",
            StudyField = "Étudiant en commerce",
            Bio = "Business & aventure 🏔️",
            IsVerified = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-5),
            UpdatedAt = DateTime.UtcNow
        };

        var userSophie = new User
        {
            Id = Guid.Parse("a1b2c3d4-0005-0000-0000-000000000005"),
            Username = "SophieDvl",
            Email = "sophie.duval@edu.fr",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Sophie Duval",
            Age = 23,
            ProfilePictureUrl = "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=200",
            StudyField = "Étudiante en langues",
            Bio = "Polyglotte et globe-trotteuse 🗺️",
            IsVerified = false,
            CreatedAt = DateTime.UtcNow.AddMonths(-2),
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(userTheo, userAntoine, userEmma, userLucas, userSophie);

        // ── User Interests ──
        var interests = new[]
        {
            new UserInterest { Id = Guid.NewGuid(), UserId = userTheo.Id, Label = "Sport", Icon = "sparkles" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userTheo.Id, Label = "Cuisine", Icon = "restaurant" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userTheo.Id, Label = "Culture", Icon = "book" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userAntoine.Id, Label = "Tech", Icon = "laptop" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userAntoine.Id, Label = "Gaming", Icon = "game-controller" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userEmma.Id, Label = "Art", Icon = "color-palette" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userEmma.Id, Label = "Photographie", Icon = "camera" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userLucas.Id, Label = "Randonnée", Icon = "walk" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userLucas.Id, Label = "Surf", Icon = "water" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userSophie.Id, Label = "Langues", Icon = "chatbubbles" },
            new UserInterest { Id = Guid.NewGuid(), UserId = userSophie.Id, Label = "Musique", Icon = "musical-notes" },
        };
        context.UserInterests.AddRange(interests);

        // ── Destinations ──
        var destBali = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0001-0000-0000-000000000001"),
            Name = "Bali", Country = "Indonésie", Region = "Asie du Sud-Est",
            ImageUrl = "https://images.unsplash.com/photo-1537996194471-e657df975ab4?w=800",
            IsActive = true
        };
        var destParis = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0002-0000-0000-000000000002"),
            Name = "Paris", Country = "France", Region = "Île-de-France",
            ImageUrl = "https://images.unsplash.com/photo-1502602898657-3e91760cbb34?w=800",
            IsActive = true
        };
        var destTokyo = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0003-0000-0000-000000000003"),
            Name = "Tokyo", Country = "Japon", Region = "Kantō",
            ImageUrl = "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=800",
            IsActive = true
        };
        var destBarcelona = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0004-0000-0000-000000000004"),
            Name = "Barcelone", Country = "Espagne", Region = "Catalogne",
            ImageUrl = "https://images.unsplash.com/photo-1583422409516-2895a77efded?w=800",
            IsActive = true
        };
        var destLisbon = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0005-0000-0000-000000000005"),
            Name = "Lisbonne", Country = "Portugal", Region = "Estremadura",
            ImageUrl = "https://images.unsplash.com/photo-1585208798174-6cedd86e019a?w=800",
            IsActive = true
        };
        var destBerlin = new Destination
        {
            Id = Guid.Parse("d1d2d3d4-0006-0000-0000-000000000006"),
            Name = "Berlin", Country = "Allemagne", Region = "Berlin-Brandebourg",
            ImageUrl = "https://images.unsplash.com/photo-1560969184-10fe8719e047?w=800",
            IsActive = true
        };

        context.Destinations.AddRange(destBali, destParis, destTokyo, destBarcelona, destLisbon, destBerlin);

        // ── Trips ──
        var tripBali = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0001-0000-0000-000000000001"),
            Title = "Appartement moderne - Seminyak",
            Description = "Découvrez Bali dans un appartement moderne situé au cœur de Seminyak. Plages, temples et rizières vous attendent pour une aventure inoubliable.",
            DepartureCity = "France",
            ArrivalCity = "Bali",
            ArrivalCountry = "Indonésie",
            StartDate = new DateOnly(2026, 1, 15),
            EndDate = new DateOnly(2026, 8, 1),
            Price = 450m,
            TotalSpots = 4,
            AvailableSpots = 2,
            ImageUrl = "https://images.unsplash.com/photo-1537996194471-e657df975ab4?w=800",
            Latitude = -8.3405,
            Longitude = 115.0920,
            IsActive = true,
            OrganizerId = userTheo.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-30),
            UpdatedAt = DateTime.UtcNow
        };

        var tripTokyo = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0002-0000-0000-000000000002"),
            Title = "Erasmus à Tokyo - Shibuya",
            Description = "Vivez l'expérience japonaise à Tokyo ! Logement proche de Shibuya, cours de japonais inclus et immersion culturelle totale.",
            DepartureCity = "France",
            ArrivalCity = "Tokyo",
            ArrivalCountry = "Japon",
            StartDate = new DateOnly(2026, 3, 1),
            EndDate = new DateOnly(2026, 9, 30),
            Price = 680m,
            TotalSpots = 3,
            AvailableSpots = 3,
            ImageUrl = "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=800",
            Latitude = 35.6762,
            Longitude = 139.6503,
            IsActive = true,
            OrganizerId = userAntoine.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-20),
            UpdatedAt = DateTime.UtcNow
        };

        var tripBarcelona = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0003-0000-0000-000000000003"),
            Title = "Colocation étudiante - Barcelone",
            Description = "Colocation dans le quartier de Gràcia avec 5 autres étudiants Erasmus. Ambiance festive et ensoleillée garantie !",
            DepartureCity = "France",
            ArrivalCity = "Barcelone",
            ArrivalCountry = "Espagne",
            StartDate = new DateOnly(2026, 2, 1),
            EndDate = new DateOnly(2026, 7, 15),
            Price = 380m,
            TotalSpots = 6,
            AvailableSpots = 4,
            ImageUrl = "https://images.unsplash.com/photo-1583422409516-2895a77efded?w=800",
            Latitude = 41.3874,
            Longitude = 2.1686,
            IsActive = true,
            OrganizerId = userLucas.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-15),
            UpdatedAt = DateTime.UtcNow
        };

        var tripLisbon = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0004-0000-0000-000000000004"),
            Title = "Lisbonne - Alfama Studio",
            Description = "Studio cosy dans le quartier historique d'Alfama. Vue sur le Tage et accès facile aux universités partenaires.",
            DepartureCity = "France",
            ArrivalCity = "Lisbonne",
            ArrivalCountry = "Portugal",
            StartDate = new DateOnly(2026, 4, 1),
            EndDate = new DateOnly(2026, 12, 20),
            Price = 320m,
            TotalSpots = 2,
            AvailableSpots = 1,
            ImageUrl = "https://images.unsplash.com/photo-1585208798174-6cedd86e019a?w=800",
            Latitude = 38.7223,
            Longitude = -9.1393,
            IsActive = true,
            OrganizerId = userEmma.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            UpdatedAt = DateTime.UtcNow
        };

        var tripBerlin = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0005-0000-0000-000000000005"),
            Title = "Berlin Kreuzberg - WG étudiant",
            Description = "Rejoignez une WG (colocation) dans le quartier branché de Kreuzberg. Art, musique et startup scene au rendez-vous.",
            DepartureCity = "France",
            ArrivalCity = "Berlin",
            ArrivalCountry = "Allemagne",
            StartDate = new DateOnly(2026, 5, 1),
            EndDate = new DateOnly(2026, 11, 30),
            Price = 420m,
            TotalSpots = 5,
            AvailableSpots = 5,
            ImageUrl = "https://images.unsplash.com/photo-1560969184-10fe8719e047?w=800",
            Latitude = 52.5200,
            Longitude = 13.4050,
            IsActive = true,
            OrganizerId = userSophie.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow
        };

        var tripParis = new Trip
        {
            Id = Guid.Parse("b1b2b3b4-0006-0000-0000-000000000006"),
            Title = "Semestre à Paris - Quartier Latin",
            Description = "Immersion parisienne dans le Quartier Latin. Idéal pour les études littéraires et les amoureux de la culture française.",
            DepartureCity = "Allemagne",
            ArrivalCity = "Paris",
            ArrivalCountry = "France",
            StartDate = new DateOnly(2026, 9, 1),
            EndDate = new DateOnly(2027, 1, 31),
            Price = 550m,
            TotalSpots = 3,
            AvailableSpots = 3,
            ImageUrl = "https://images.unsplash.com/photo-1502602898657-3e91760cbb34?w=800",
            Latitude = 48.8566,
            Longitude = 2.3522,
            IsActive = true,
            OrganizerId = userTheo.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            UpdatedAt = DateTime.UtcNow
        };

        context.Trips.AddRange(tripBali, tripTokyo, tripBarcelona, tripLisbon, tripBerlin, tripParis);

        // ── Program Items ──
        var programItems = new[]
        {
            // Bali
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBali.Id, Icon = "tent", Label = "Expéditions" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBali.Id, Icon = "silverware-fork-knife", Label = "Dégustations" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBali.Id, Icon = "water", Label = "Surf & plongée" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBali.Id, Icon = "temple-hindu", Label = "Visites de temples" },
            // Tokyo
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripTokyo.Id, Icon = "school", Label = "Cours de japonais" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripTokyo.Id, Icon = "noodles", Label = "Gastronomie locale" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripTokyo.Id, Icon = "torii-gate", Label = "Sanctuaires & temples" },
            // Barcelona
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBarcelona.Id, Icon = "beach", Label = "Plage & détente" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBarcelona.Id, Icon = "palette", Label = "Visite Sagrada Família" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBarcelona.Id, Icon = "music", Label = "Vie nocturne" },
            // Lisbon
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripLisbon.Id, Icon = "tram", Label = "Tram 28 & quartiers" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripLisbon.Id, Icon = "egg-fried", Label = "Pastéis de Belém" },
            // Berlin
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBerlin.Id, Icon = "wall", Label = "East Side Gallery" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBerlin.Id, Icon = "beer", Label = "Biergarten" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripBerlin.Id, Icon = "laptop", Label = "Startup meetups" },
            // Paris
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripParis.Id, Icon = "eiffel-tower", Label = "Tour Eiffel" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripParis.Id, Icon = "wine", Label = "Dégustation de vins" },
            new ProgramItem { Id = Guid.NewGuid(), TripId = tripParis.Id, Icon = "museum", Label = "Musées & expositions" },
        };
        context.ProgramItems.AddRange(programItems);

        // ── Booking Requests ──
        var bookings = new[]
        {
            // Antoine et Emma ont rejoint le trip Bali (accepted)
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id, UserId = userAntoine.Id,
                Status = BookingStatus.Accepted, Message = "Trop hâte de découvrir Bali !",
                CreatedAt = DateTime.UtcNow.AddDays(-25), UpdatedAt = DateTime.UtcNow.AddDays(-24)
            },
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id, UserId = userEmma.Id,
                Status = BookingStatus.Accepted, Message = "J'adore la photographie, Bali sera parfait 📸",
                CreatedAt = DateTime.UtcNow.AddDays(-22), UpdatedAt = DateTime.UtcNow.AddDays(-21)
            },
            // Sophie a une demande pending pour Bali
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id, UserId = userSophie.Id,
                Status = BookingStatus.Pending, Message = "Est-ce que c'est possible de venir avec un animal ?",
                CreatedAt = DateTime.UtcNow.AddDays(-5), UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            // Lucas a demandé Tokyo
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripTokyo.Id, UserId = userLucas.Id,
                Status = BookingStatus.Pending, Message = "Je voudrais apprendre le japonais !",
                CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow.AddDays(-10)
            },
            // Theo a été rejeté de Barcelone
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripBarcelona.Id, UserId = userTheo.Id,
                Status = BookingStatus.Rejected, Message = null,
                CreatedAt = DateTime.UtcNow.AddDays(-12), UpdatedAt = DateTime.UtcNow.AddDays(-11)
            },
            // Emma a demandé Lisbonne (accepted - c'est elle l'organisatrice donc on met Antoine)
            new BookingRequest
            {
                Id = Guid.NewGuid(), TripId = tripLisbon.Id, UserId = userAntoine.Id,
                Status = BookingStatus.Accepted, Message = "Le Portugal me fait rêver !",
                CreatedAt = DateTime.UtcNow.AddDays(-8), UpdatedAt = DateTime.UtcNow.AddDays(-7)
            },
        };
        context.BookingRequests.AddRange(bookings);

        // ── Reviews ──
        var reviews = new[]
        {
            new Review
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id,
                ReviewerId = userAntoine.Id, TargetUserId = userTheo.Id,
                Rating = 5, Comment = "Super voyage, je recommande ! Théo est un organisateur au top 🔥",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Review
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id,
                ReviewerId = userEmma.Id, TargetUserId = userTheo.Id,
                Rating = 5, Comment = "Expérience incroyable, tout était parfaitement organisé.",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            },
            new Review
            {
                Id = Guid.NewGuid(), TripId = tripBali.Id,
                ReviewerId = userEmma.Id, TargetUserId = userTheo.Id,
                Rating = 4, Comment = "Très bien, juste un petit souci logistique au début.",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new Review
            {
                Id = Guid.NewGuid(), TripId = null,
                ReviewerId = userLucas.Id, TargetUserId = userTheo.Id,
                Rating = 5, Comment = "Théo est vraiment fiable et sympa, je recommande !",
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Review
            {
                Id = Guid.NewGuid(), TripId = null,
                ReviewerId = userSophie.Id, TargetUserId = userAntoine.Id,
                Rating = 4, Comment = "Antoine est très réactif et de bons conseils.",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new Review
            {
                Id = Guid.NewGuid(), TripId = tripLisbon.Id,
                ReviewerId = userAntoine.Id, TargetUserId = userEmma.Id,
                Rating = 5, Comment = "Emma a organisé un séjour parfait à Lisbonne !",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
        };
        context.Reviews.AddRange(reviews);

        // ── Favorites ──
        var favorites = new[]
        {
            new Favorite { Id = Guid.NewGuid(), UserId = userAntoine.Id, TripId = tripBali.Id, CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new Favorite { Id = Guid.NewGuid(), UserId = userAntoine.Id, TripId = tripTokyo.Id, CreatedAt = DateTime.UtcNow.AddDays(-18) },
            new Favorite { Id = Guid.NewGuid(), UserId = userEmma.Id, TripId = tripBarcelona.Id, CreatedAt = DateTime.UtcNow.AddDays(-12) },
            new Favorite { Id = Guid.NewGuid(), UserId = userEmma.Id, TripId = tripBerlin.Id, CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new Favorite { Id = Guid.NewGuid(), UserId = userLucas.Id, TripId = tripBali.Id, CreatedAt = DateTime.UtcNow.AddDays(-15) },
            new Favorite { Id = Guid.NewGuid(), UserId = userSophie.Id, TripId = tripParis.Id, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Favorite { Id = Guid.NewGuid(), UserId = userTheo.Id, TripId = tripLisbon.Id, CreatedAt = DateTime.UtcNow.AddDays(-7) },
        };
        context.Favorites.AddRange(favorites);

        // ── Recommendations ──
        var recommendations = new[]
        {
            new Recommendation { Id = Guid.NewGuid(), UserId = userAntoine.Id, TripId = tripBarcelona.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userAntoine.Id, TripId = tripBerlin.Id, IsForYou = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userEmma.Id, TripId = tripTokyo.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userEmma.Id, TripId = tripParis.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userLucas.Id, TripId = tripBerlin.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userLucas.Id, TripId = tripLisbon.Id, IsForYou = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userSophie.Id, TripId = tripTokyo.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userTheo.Id, TripId = tripBarcelona.Id, IsForYou = true, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new Recommendation { Id = Guid.NewGuid(), UserId = userTheo.Id, TripId = tripBerlin.Id, IsForYou = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
        };
        context.Recommendations.AddRange(recommendations);

        // ── Recent Searches ──
        var recentSearches = new[]
        {
            new RecentSearch { Id = Guid.NewGuid(), UserId = userAntoine.Id, Query = "Bali", Destination = "Bali", SubLabel = "Indonésie, Asie du Sud-Est", IconType = "globe-outline", SearchedAt = DateTime.UtcNow.AddHours(-2) },
            new RecentSearch { Id = Guid.NewGuid(), UserId = userAntoine.Id, Query = "Tokyo", Destination = "Tokyo", SubLabel = "Japon, Kantō", IconType = "globe-outline", SearchedAt = DateTime.UtcNow.AddHours(-5) },
            new RecentSearch { Id = Guid.NewGuid(), UserId = userEmma.Id, Query = "Paris", Destination = "Paris", SubLabel = "Île-de-France, France", IconType = "globe-outline", SearchedAt = DateTime.UtcNow.AddHours(-1) },
            new RecentSearch { Id = Guid.NewGuid(), UserId = userEmma.Id, Query = "Nature", Destination = null, SubLabel = "Voyages nature", IconType = "leaf-outline", SearchedAt = DateTime.UtcNow.AddDays(-1) },
            new RecentSearch { Id = Guid.NewGuid(), UserId = userLucas.Id, Query = "Surf", Destination = null, SubLabel = "Activités aquatiques", IconType = "water-outline", SearchedAt = DateTime.UtcNow.AddHours(-3) },
            new RecentSearch { Id = Guid.NewGuid(), UserId = userSophie.Id, Query = "Barcelone", Destination = "Barcelone", SubLabel = "Catalogne, Espagne", IconType = "globe-outline", SearchedAt = DateTime.UtcNow.AddHours(-8) },
        };
        context.RecentSearches.AddRange(recentSearches);

        await context.SaveChangesAsync();
    }
}







