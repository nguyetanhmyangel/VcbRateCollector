using VcbRateCollector.Models;

namespace VcbRateCollector.Repositories;

public interface IRateRepository
{
    Task UpsertAsync(ExchangeRate rate);
    Task UpsertWithTransactionAsync(ExchangeRate rate);
}

