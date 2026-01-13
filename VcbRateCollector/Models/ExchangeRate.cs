namespace VcbRateCollector.Models;

public class ExchangeRate
{
    public string CurrencyCode { get; set; } = "USD";
    public decimal Buy { get; set; }
    public decimal Transfer { get; set; }
    public decimal Sell { get; set; }
    public DateTime RateDate { get; set; }

}
