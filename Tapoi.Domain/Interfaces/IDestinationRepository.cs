using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface IDestinationRepository
{
    Task<IEnumerable<Destination>> GetAllActiveAsync();
    Task<Destination?> GetByIdAsync(Guid id);
}

