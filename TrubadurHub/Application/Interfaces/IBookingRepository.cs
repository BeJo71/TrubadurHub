using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IBookingRepository
    {
        Task<int> AddAsync(BookingRequest req, CancellationToken ct);
        Task<IReadOnlyList<BookingRequest>> GetAllAsync(CancellationToken ct);
        Task<BookingRequest?> GetByIdAsync(int id, CancellationToken ct);
        Task MarkHandledAsync(int id, CancellationToken ct);
        Task<bool> ExistsOnDateAsync(DateTime dateUtc, CancellationToken ct); 
        Task<IReadOnlyList<BookingRequest>> ListAsync(bool includeHandled, CancellationToken ct);

        Task DeleteAsync(int id, CancellationToken ct);


    }
}
