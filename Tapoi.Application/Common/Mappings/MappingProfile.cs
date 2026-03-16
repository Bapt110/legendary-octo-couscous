using AutoMapper;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;

namespace Tapoi.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserInterest, UserInterestDto>();

        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.AverageRating, opt => opt.Ignore())
            .ForMember(d => d.ReviewCount, opt => opt.Ignore());

        CreateMap<Trip, TripSummaryDto>()
            .ForMember(d => d.IsFavorite, opt => opt.Ignore())
            .ForMember(d => d.IsForYou, opt => opt.Ignore());

        CreateMap<ProgramItem, ProgramItemDto>();

        CreateMap<Trip, TripDetailDto>()
            .ForMember(d => d.IsFavorite, opt => opt.Ignore())
            .ForMember(d => d.Organizer, opt => opt.Ignore())
            .ForMember(d => d.Reviews, opt => opt.Ignore());

        CreateMap<BookingRequest, BookingRequestDto>()
            .ForMember(d => d.TripTitle, opt => opt.MapFrom(s => s.Trip.Title))
            .ForMember(d => d.UserFullName, opt => opt.MapFrom(s => s.User.FullName))
            .ForMember(d => d.UserProfilePictureUrl, opt => opt.MapFrom(s => s.User.ProfilePictureUrl))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));

        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.ReviewerUsername, opt => opt.MapFrom(s => s.Reviewer.Username))
            .ForMember(d => d.ReviewerImageUrl, opt => opt.MapFrom(s => s.Reviewer.ProfilePictureUrl));

        CreateMap<Recommendation, RecommendationDto>()
            .ForMember(d => d.Trip, opt => opt.Ignore());

        CreateMap<RecentSearch, RecentSearchDto>();

        CreateMap<Destination, DestinationDto>();
    }
}

