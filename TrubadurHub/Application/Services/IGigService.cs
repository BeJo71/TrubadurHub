using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain;

namespace Application.Services
{
    public interface IGigService
    {
        Task<int> CreateAsync(GigCreateDto dto, CancellationToken ct);
        Task<IReadOnlyList<Gig>> UpcomingAsync(CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
        Task UpdateAsync(int id, GigCreateDto dto, CancellationToken ct); 
    }
}
