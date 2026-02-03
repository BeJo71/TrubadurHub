using Domain.Models;

namespace Application.Interfaces;

public interface INewsRepository
{
    Task<IReadOnlyList<NewsPosts>> ListAsync(bool includeUnpublished, CancellationToken ct);
    Task<NewsPosts?> GetByIdAsync(int id, CancellationToken ct);
    Task<NewsPosts?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<int> AddAsync(NewsPosts post, CancellationToken ct);
    Task UpdateAsync(NewsPosts post, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

