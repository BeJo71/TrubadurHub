using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain;

namespace Application.Interfaces
{
    public interface IGigRepository
    {
        Task<int> AddAsync(Gig gig, CancellationToken ct);
        Task<IReadOnlyList<Gig>> GetUpcomingAsync(DateTime fromUtc, CancellationToken ct);
        Task<Gig?> GetByIdAsync(int id, CancellationToken ct);  
        Task DeleteAsync(int id, CancellationToken ct);          
        Task UpdateAsync(Gig gig, CancellationToken ct);         
    }
}
