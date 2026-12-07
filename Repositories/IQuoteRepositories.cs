
using QuotesApi.Models;

namespace QuotesApi.Repositories;

public interface IQuoteRepositories
{
    Task<(List<Quote> items, int totalCount)> GetPagedAsync(
        int page, int size, CancellationToken ct);

    Task<Quote> AddAsync(
        Quote quote, CancellationToken ct);

    Task<Quote?> GetByIdAsync(
        int id, CancellationToken ct);

    Task<bool> DeleteAsync(
        int id, CancellationToken ct);
}
