using VcbRateCollector.Models;

namespace VcbRateCollector.Services;

public interface IVietcombankService
{
    Task<ExchangeRate?> GetRateAsync();
}
