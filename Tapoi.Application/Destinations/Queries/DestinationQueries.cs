using AutoMapper;
using MediatR;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Destinations.Queries;

// --- Get All Destinations ---
public record GetDestinationsQuery : IRequest<IEnumerable<DestinationDto>>;

public class GetDestinationsQueryHandler : IRequestHandler<GetDestinationsQuery, IEnumerable<DestinationDto>>
{
    private readonly IDestinationRepository _repo;
    private readonly IMapper _mapper;

    public GetDestinationsQueryHandler(IDestinationRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DestinationDto>> Handle(GetDestinationsQuery request, CancellationToken cancellationToken)
    {
        var destinations = await _repo.GetAllActiveAsync();
        return _mapper.Map<IEnumerable<DestinationDto>>(destinations);
    }
}

// --- Get Destination By Id ---
public record GetDestinationByIdQuery(Guid DestinationId) : IRequest<DestinationDto>;

public class GetDestinationByIdQueryHandler : IRequestHandler<GetDestinationByIdQuery, DestinationDto>
{
    private readonly IDestinationRepository _repo;
    private readonly IMapper _mapper;

    public GetDestinationByIdQueryHandler(IDestinationRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<DestinationDto> Handle(GetDestinationByIdQuery request, CancellationToken cancellationToken)
    {
        var destination = await _repo.GetByIdAsync(request.DestinationId)
            ?? throw new NotFoundException(nameof(Destination), request.DestinationId);

        return _mapper.Map<DestinationDto>(destination);
    }
}

