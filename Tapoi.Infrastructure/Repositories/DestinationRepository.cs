using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class DestinationRepository : IDestinationRepository
{
    private readonly AppDbContext _context;

    public DestinationRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Destination>> GetAllActiveAsync() =>
        await _context.Destinations.Where(d => d.IsActive).ToListAsync();

    public async Task<Destination?> GetByIdAsync(Guid id) =>
        await _context.Destinations.FirstOrDefaultAsync(d => d.Id == id);
}

