# Spécification API — TAPOI (Erasmus Travel App)
## .NET 10 — Clean Architecture + CQRS (MediatR) + EF Core

---

## Contexte de l'application

TAPOI est une application mobile (Expo / React Native) permettant à des étudiants de :
- Parcourir et rechercher des destinations / voyages Erasmus
- Consulter des recommandations personnalisées
- Voir le détail d'un voyage (programme, trajet, organisateur, carte)
- Envoyer une demande de rejoindre un voyage
- Gérer leur profil (bio, centres d'intérêt, avis reçus)
- Mettre des voyages en favoris
- Effectuer des recherches récentes

---

## Architecture cible

```
src/
├── Tapoi.Domain/              # Entités, enums, Value Objects, interfaces de dépôt
├── Tapoi.Application/         # CQRS (Commands/Queries), DTOs, Validators, Interfaces
├── Tapoi.Infrastructure/      # EF Core, Repositories, Services externes (stockage images, etc.)
└── Tapoi.API/                 # ASP.NET Core Web API, Controllers, Middlewares, DI
```

**Packages recommandés :**
- `MediatR` — dispatcher CQRS
- `FluentValidation` — validation des commandes/requêtes
- `AutoMapper` — mapping entités ↔ DTOs
- `Microsoft.EntityFrameworkCore` + provider (SQL Server ou PostgreSQL)
- `Microsoft.AspNetCore.Authentication.JwtBearer` — auth JWT
- `BCrypt.Net-Next` — hachage des mots de passe

---

## 1. Entités du Domaine (`Tapoi.Domain`)

### 1.1 `User`
Représente un étudiant / utilisateur de l'application.

```
User
├── Id               : Guid
├── Username         : string          // pseudo affiché (ex: "ThéoDLV")
├── Email            : string
├── PasswordHash     : string
├── FullName         : string          // prénom + nom complet
├── Age              : int?
├── ProfilePictureUrl: string?
├── StudyField       : string?         // ex: "Étudiant en médecine"
├── Bio              : string?         // citation / présentation personnelle
├── IsVerified       : bool            // badge "certifié"
├── CreatedAt        : DateTime
├── UpdatedAt        : DateTime
│
├── Interests        : ICollection<UserInterest>
├── SentRequests     : ICollection<BookingRequest>
├── RecentSearches   : ICollection<RecentSearch>
├── Reviews          : ICollection<Review>         // avis reçus
├── Trips            : ICollection<Trip>           // voyages organisés
└── Favorites        : ICollection<Favorite>
```

### 1.2 `Trip`
Représente un voyage / colocation Erasmus proposé.

```
Trip
├── Id               : Guid
├── Title            : string          // ex: "Appartement moderne - Seminyak"
├── Description      : string?
├── DepartureCity    : string          // ex: "France"
├── ArrivalCity      : string          // ex: "Bali"
├── ArrivalCountry   : string?
├── StartDate        : DateOnly
├── EndDate          : DateOnly
├── Price            : decimal         // en euros
├── TotalSpots       : int             // nombre de places total
├── AvailableSpots   : int             // places restantes
├── ImageUrl         : string?
├── Latitude         : double?         // pour la carte
├── Longitude        : double?
├── IsActive         : bool
├── CreatedAt        : DateTime
├── UpdatedAt        : DateTime
│
├── OrganizerId      : Guid            // FK → User
├── Organizer        : User
├── ProgramItems     : ICollection<ProgramItem>
├── BookingRequests  : ICollection<BookingRequest>
└── Reviews          : ICollection<Review>
```

### 1.3 `ProgramItem`
Représente une activité dans le programme d'un voyage.

```
ProgramItem
├── Id       : Guid
├── TripId   : Guid
├── Trip     : Trip
├── Icon     : string   // nom d'icône (ex: "tent", "silverware-fork-knife")
└── Label    : string   // ex: "Expéditions", "Dégustations"
```

### 1.4 `BookingRequest`
Demande d'un utilisateur pour rejoindre un voyage.

```
BookingRequest
├── Id          : Guid
├── TripId      : Guid
├── Trip        : Trip
├── UserId      : Guid
├── User        : User
├── Status      : BookingStatus   // Pending, Accepted, Rejected
├── Message     : string?         // message optionnel du demandeur
├── CreatedAt   : DateTime
└── UpdatedAt   : DateTime
```

**Enum `BookingStatus` :** `Pending = 0`, `Accepted = 1`, `Rejected = 2`

### 1.5 `Review`
Avis laissé par un utilisateur sur un organisateur / voyage.

```
Review
├── Id           : Guid
├── TripId       : Guid?       // avis lié à un voyage spécifique (optionnel)
├── Trip         : Trip?
├── ReviewerId   : Guid        // celui qui rédige l'avis
├── Reviewer     : User
├── TargetUserId : Guid        // organisateur noté
├── TargetUser   : User
├── Rating       : int         // 1 à 5
├── Comment      : string?
└── CreatedAt    : DateTime
```

### 1.6 `Destination` (Catalogue)
Destination générique proposée sur la page d'accueil / catégories.

```
Destination
├── Id       : Guid
├── Name     : string      // ex: "Paris", "Bali", "Tokyo"
├── Country  : string?
├── Region   : string?     // ex: "Île de France"
├── ImageUrl : string?
└── IsActive : bool
```

### 1.7 `Recommendation`
Recommandation personnalisée générée pour un utilisateur.

```
Recommendation
├── Id          : Guid
├── UserId      : Guid
├── User        : User
├── TripId      : Guid
├── Trip        : Trip
├── IsForYou    : bool        // tag "for you"
├── CreatedAt   : DateTime
└── ExpiresAt   : DateTime?
```

### 1.8 `RecentSearch`
Historique des recherches d'un utilisateur.

```
RecentSearch
├── Id           : Guid
├── UserId       : Guid
├── User         : User
├── Query        : string      // terme recherché
├── Destination  : string?     // destination (ex: "Paris")
├── SubLabel     : string?     // ex: "Île de France, France"
├── SearchedAt   : DateTime
└── IconType     : string?     // "globe-outline", "leaf-outline", "bus-outline"
```

### 1.9 `Favorite`
Voyage mis en favori par un utilisateur.

```
Favorite
├── Id        : Guid
├── UserId    : Guid
├── User      : User
├── TripId    : Guid
├── Trip      : Trip
└── CreatedAt : DateTime
```

### 1.10 `UserInterest`
Centre d'intérêt d'un utilisateur.

```
UserInterest
├── Id       : Guid
├── UserId   : Guid
├── User     : User
├── Label    : string   // ex: "Centre un"
└── Icon     : string   // nom d'icône
```

---

## 2. Cas d'usage — Commands & Queries CQRS

### 2.1 Authentification & Utilisateurs

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetUserProfileQuery` | Profil complet d'un utilisateur | `UserId: Guid` | `UserProfileDto` |
| `GetCurrentUserQuery` | Profil de l'utilisateur connecté | *(from JWT)* | `UserProfileDto` |
| `GetUserReviewsQuery` | Avis reçus par un utilisateur | `TargetUserId: Guid`, `Page`, `PageSize` | `PagedResult<ReviewDto>` |
| `GetUserStatsQuery` | Stats (note moyenne, nb avis) | `UserId: Guid` | `UserStatsDto` |

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `RegisterUserCommand` | Inscription | `Username`, `Email`, `Password`, `FullName`, `Age?`, `StudyField?` |
| `LoginUserCommand` | Connexion → retourne JWT | `Email`, `Password` |
| `UpdateUserProfileCommand` | Mise à jour du profil | `UserId`, `FullName?`, `Bio?`, `Age?`, `StudyField?`, `ProfilePictureUrl?` |
| `AddUserInterestCommand` | Ajouter un centre d'intérêt | `UserId`, `Label`, `Icon` |
| `RemoveUserInterestCommand` | Supprimer un centre d'intérêt | `UserId`, `InterestId` |

---

### 2.2 Destinations & Catégories

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetDestinationsQuery` | Liste des destinations actives | *(aucun)* | `IEnumerable<DestinationDto>` |
| `GetDestinationByIdQuery` | Détail d'une destination | `DestinationId: Guid` | `DestinationDto` |

---

### 2.3 Voyages (Trips)

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `SearchTripsQuery` | Recherche filtrée de voyages | `Query?`, `ArrivalCity?`, `MinPrice?`, `MaxPrice?`, `StartDate?`, `EndDate?`, `SortBy?` (`date`/`price`/`style`), `Page`, `PageSize` | `PagedResult<TripSummaryDto>` |
| `GetTripByIdQuery` | Détail complet d'un voyage | `TripId: Guid` | `TripDetailDto` |
| `GetFeaturedTripQuery` | Voyage mis en avant (accueil) | *(aucun)* | `TripSummaryDto` |
| `GetTripsByOrganizerQuery` | Voyages d'un organisateur | `OrganizerId: Guid` | `IEnumerable<TripSummaryDto>` |
| `GetTripReviewsQuery` | Avis d'un voyage | `TripId: Guid`, `Page`, `PageSize` | `PagedResult<ReviewDto>` |

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `CreateTripCommand` | Créer un nouveau voyage | `OrganizerId`, `Title`, `Description`, `DepartureCity`, `ArrivalCity`, `ArrivalCountry?`, `StartDate`, `EndDate`, `Price`, `TotalSpots`, `ImageUrl?`, `Latitude?`, `Longitude?`, `ProgramItems: List<ProgramItemDto>` |
| `UpdateTripCommand` | Modifier un voyage existant | `TripId`, `Title?`, `Description?`, `Price?`, `AvailableSpots?`, `ImageUrl?`, `ProgramItems?` |
| `DeleteTripCommand` | Supprimer/désactiver un voyage | `TripId`, `OrganizerId` |

---

### 2.4 Demandes de réservation (BookingRequests)

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetBookingRequestsByTripQuery` | Demandes reçues sur un voyage | `TripId: Guid`, `OrganizerId: Guid` | `IEnumerable<BookingRequestDto>` |
| `GetMyBookingRequestsQuery` | Demandes envoyées par l'utilisateur | `UserId: Guid` | `IEnumerable<BookingRequestDto>` |

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `SendBookingRequestCommand` | Envoyer une demande de rejoindre | `TripId`, `UserId`, `Message?` |
| `AcceptBookingRequestCommand` | Accepter une demande | `RequestId`, `OrganizerId` |
| `RejectBookingRequestCommand` | Refuser une demande | `RequestId`, `OrganizerId` |
| `CancelBookingRequestCommand` | Annuler sa propre demande | `RequestId`, `UserId` |

---

### 2.5 Recommandations

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetRecommendationsQuery` | Recommandations pour l'accueil | `UserId: Guid`, `Limit?: int` | `IEnumerable<RecommendationDto>` |

---

### 2.6 Recherches récentes

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetRecentSearchesQuery` | Historique des recherches | `UserId: Guid` | `IEnumerable<RecentSearchDto>` |

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `SaveRecentSearchCommand` | Enregistrer une recherche | `UserId`, `Query`, `Destination?`, `SubLabel?`, `IconType?` |
| `ClearRecentSearchesCommand` | Effacer tout l'historique | `UserId` |

---

### 2.7 Favoris

#### Queries
| Query | Description | Paramètres | Retour |
|---|---|---|---|
| `GetFavoritesQuery` | Voyages mis en favori | `UserId: Guid` | `IEnumerable<TripSummaryDto>` |

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `AddFavoriteCommand` | Ajouter un favori | `UserId`, `TripId` |
| `RemoveFavoriteCommand` | Retirer un favori | `UserId`, `TripId` |

---

### 2.8 Avis (Reviews)

#### Commands
| Command | Description | Paramètres |
|---|---|---|
| `CreateReviewCommand` | Laisser un avis | `ReviewerId`, `TargetUserId`, `TripId?`, `Rating`, `Comment?` |

---

## 3. DTOs (Application Layer)

### `UserProfileDto`
```json
{
  "id": "guid",
  "username": "ThéoDLV",
  "fullName": "Théodort de la Vesga",
  "age": 28,
  "studyField": "Étudiant en médecine",
  "bio": "...",
  "profilePictureUrl": "https://...",
  "isVerified": true,
  "averageRating": 5.0,
  "reviewCount": 12,
  "interests": [{ "id": "guid", "label": "Sport", "icon": "sparkles" }]
}
```

### `TripSummaryDto`
```json
{
  "id": "guid",
  "title": "Appartement moderne - Seminyak",
  "description": "4 places disponibles",
  "departureCity": "France",
  "arrivalCity": "Bali",
  "startDate": "2025-01-15",
  "endDate": "2025-08-01",
  "price": 450.00,
  "availableSpots": 4,
  "imageUrl": "https://...",
  "isFavorite": false,
  "isForYou": true
}
```

### `TripDetailDto`
```json
{
  "id": "guid",
  "title": "Erasmus à Bali",
  "description": "Description de l'Erasmus ici...",
  "departureCity": "France",
  "arrivalCity": "Bali",
  "startDate": "2025-01-15",
  "endDate": "2025-08-01",
  "price": 400.00,
  "availableSpots": 2,
  "totalSpots": 4,
  "imageUrl": "https://...",
  "latitude": -8.3405,
  "longitude": 115.0920,
  "isFavorite": false,
  "organizer": { /* UserProfileDto allégé */ },
  "programItems": [
    { "id": "guid", "icon": "tent", "label": "Expéditions" }
  ],
  "reviews": [ /* ReviewDto[] */ ]
}
```

### `BookingRequestDto`
```json
{
  "id": "guid",
  "tripId": "guid",
  "tripTitle": "Erasmus à Bali",
  "userId": "guid",
  "userFullName": "...",
  "userProfilePictureUrl": "...",
  "status": "Pending",
  "message": "...",
  "createdAt": "2025-02-28T10:00:00Z"
}
```

### `ReviewDto`
```json
{
  "id": "guid",
  "reviewerUsername": "AntoineBl",
  "reviewerImageUrl": "https://...",
  "rating": 5,
  "comment": "Super voyage je recommande !",
  "createdAt": "2025-02-26T00:00:00Z"
}
```

### `RecommendationDto`
```json
{
  "id": "guid",
  "trip": { /* TripSummaryDto */ },
  "isForYou": true
}
```

### `RecentSearchDto`
```json
{
  "id": "guid",
  "query": "Paris",
  "destination": "Paris",
  "subLabel": "Île de France, France",
  "iconType": "globe-outline",
  "searchedAt": "2025-02-28T09:00:00Z"
}
```

### `PagedResult<T>`
```json
{
  "items": [],
  "totalCount": 100,
  "page": 1,
  "pageSize": 10,
  "totalPages": 10
}
```

---

## 4. Endpoints REST suggérés

### Auth
```
POST   /api/auth/register
POST   /api/auth/login
```

### Users
```
GET    /api/users/me                          ← utilisateur connecté (JWT)
GET    /api/users/{userId}                    ← profil public
PUT    /api/users/me                          ← modifier son profil
POST   /api/users/me/interests                ← ajouter un centre d'intérêt
DELETE /api/users/me/interests/{interestId}   ← supprimer
GET    /api/users/{userId}/reviews            ← avis reçus
GET    /api/users/{userId}/stats
```

### Destinations
```
GET    /api/destinations          ← toutes les destinations actives
GET    /api/destinations/{id}
```

### Trips
```
GET    /api/trips                 ← search (query params: query, arrivalCity, minPrice, maxPrice, startDate, endDate, sortBy, page, pageSize)
GET    /api/trips/featured        ← voyage mis en avant
GET    /api/trips/{tripId}        ← détail complet
POST   /api/trips                 ← créer (auth)
PUT    /api/trips/{tripId}        ← modifier (auth, organisateur)
DELETE /api/trips/{tripId}        ← désactiver (auth, organisateur)
GET    /api/trips/{tripId}/reviews
```

### Booking Requests
```
POST   /api/trips/{tripId}/booking-requests               ← envoyer une demande
GET    /api/trips/{tripId}/booking-requests               ← demandes reçues (organisateur)
PUT    /api/booking-requests/{requestId}/accept           ← accepter
PUT    /api/booking-requests/{requestId}/reject           ← refuser
DELETE /api/booking-requests/{requestId}                  ← annuler (demandeur)
GET    /api/users/me/booking-requests                     ← mes demandes envoyées
```

### Recommendations
```
GET    /api/recommendations       ← recommandations pour l'utilisateur connecté
```

### Recent Searches
```
GET    /api/recent-searches       ← historique (auth)
POST   /api/recent-searches       ← enregistrer
DELETE /api/recent-searches       ← effacer tout
```

### Favorites
```
GET    /api/favorites             ← mes favoris (auth)
POST   /api/favorites             ← ajouter { tripId }
DELETE /api/favorites/{tripId}    ← retirer
```

### Reviews
```
POST   /api/reviews               ← créer un avis
```

---

## 5. Structure de projet recommandée (exemples de fichiers)

```
Tapoi.Domain/
  Entities/
    User.cs
    Trip.cs
    ProgramItem.cs
    BookingRequest.cs
    Review.cs
    Destination.cs
    Recommendation.cs
    RecentSearch.cs
    Favorite.cs
    UserInterest.cs
  Enums/
    BookingStatus.cs
  Interfaces/
    IUserRepository.cs
    ITripRepository.cs
    IBookingRequestRepository.cs
    IReviewRepository.cs
    IRecommendationRepository.cs
    IFavoriteRepository.cs
    IRecentSearchRepository.cs
    IDestinationRepository.cs

Tapoi.Application/
  Common/
    PagedResult.cs
    ICurrentUserService.cs
  DTOs/
    UserProfileDto.cs
    TripSummaryDto.cs
    TripDetailDto.cs
    BookingRequestDto.cs
    ReviewDto.cs
    RecommendationDto.cs
    RecentSearchDto.cs
  Users/
    Queries/GetUserProfileQuery.cs + Handler
    Queries/GetUserReviewsQuery.cs + Handler
    Commands/RegisterUserCommand.cs + Handler + Validator
    Commands/LoginUserCommand.cs + Handler
    Commands/UpdateUserProfileCommand.cs + Handler
    Commands/AddUserInterestCommand.cs + Handler
    Commands/RemoveUserInterestCommand.cs + Handler
  Trips/
    Queries/SearchTripsQuery.cs + Handler
    Queries/GetTripByIdQuery.cs + Handler
    Queries/GetFeaturedTripQuery.cs + Handler
    Commands/CreateTripCommand.cs + Handler + Validator
    Commands/UpdateTripCommand.cs + Handler
    Commands/DeleteTripCommand.cs + Handler
  BookingRequests/
    Queries/GetBookingRequestsByTripQuery.cs + Handler
    Queries/GetMyBookingRequestsQuery.cs + Handler
    Commands/SendBookingRequestCommand.cs + Handler + Validator
    Commands/AcceptBookingRequestCommand.cs + Handler
    Commands/RejectBookingRequestCommand.cs + Handler
    Commands/CancelBookingRequestCommand.cs + Handler
  Recommendations/
    Queries/GetRecommendationsQuery.cs + Handler
  RecentSearches/
    Queries/GetRecentSearchesQuery.cs + Handler
    Commands/SaveRecentSearchCommand.cs + Handler
    Commands/ClearRecentSearchesCommand.cs + Handler
  Favorites/
    Queries/GetFavoritesQuery.cs + Handler
    Commands/AddFavoriteCommand.cs + Handler
    Commands/RemoveFavoriteCommand.cs + Handler
  Reviews/
    Commands/CreateReviewCommand.cs + Handler + Validator
  Destinations/
    Queries/GetDestinationsQuery.cs + Handler
    Queries/GetDestinationByIdQuery.cs + Handler

Tapoi.Infrastructure/
  Persistence/
    TapoiDbContext.cs
    Configurations/  (EntityTypeConfiguration par entité)
    Repositories/    (implémentations des interfaces)
  Services/
    CurrentUserService.cs
    TokenService.cs   (génération JWT)

Tapoi.API/
  Controllers/
    AuthController.cs
    UsersController.cs
    TripsController.cs
    BookingRequestsController.cs
    RecommendationsController.cs
    RecentSearchesController.cs
    FavoritesController.cs
    ReviewsController.cs
    DestinationsController.cs
  Middleware/
    ExceptionHandlingMiddleware.cs
  Program.cs
```

---

## 6. Règles métier importantes à implémenter

1. **Réservation** : Un utilisateur ne peut envoyer qu'une seule demande `Pending` par voyage. Si une demande existe déjà, retourner une erreur `409 Conflict`.
2. **Places disponibles** : Lorsqu'une demande est `Accepted`, décrémenter `Trip.AvailableSpots`. Si `AvailableSpots == 0`, refuser toute nouvelle demande (`400 Bad Request`).
3. **Autorisation** : Seul l'organisateur du voyage peut `Accept`/`Reject` les demandes et modifier/supprimer son voyage.
4. **Avis** : Un avis ne peut être laissé que si l'utilisateur a eu une demande `Accepted` sur le voyage concerné.
5. **Recommandations** : La logique peut être simple dans un premier temps (voyages récents actifs avec des places disponibles, non déjà favoris, triés par date de création DESC).
6. **Recherche** : La recherche full-text porte sur `Trip.Title`, `Trip.ArrivalCity`, `Trip.Description`.
7. **Sécurité** : Tous les endpoints sauf `GET /api/trips`, `GET /api/destinations`, `POST /api/auth/*` nécessitent un JWT valide.
8. **Soft Delete** : Préférer `IsActive = false` à la suppression physique pour les `Trip`.

---

## 7. Notes d'implémentation

- Utiliser `IRequest<TResponse>` de MediatR pour toutes les Commands et Queries.
- Enregistrer un `ValidationBehavior<TRequest, TResponse>` (pipeline MediatR) pour appliquer FluentValidation automatiquement.
- Mapper via AutoMapper entre les entités EF Core et les DTOs.
- Exposer un `ICurrentUserService` injectable qui extrait l'`UserId` du JWT (via `IHttpContextAccessor`).
- La table `Recommendations` peut être pré-générée via un job ou calculée à la volée selon la complexité souhaitée.
- Utiliser des `record` C# pour les Commands/Queries afin d'avoir l'immuabilité.

