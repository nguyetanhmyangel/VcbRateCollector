using System.Xml.Linq;
using VcbRateCollector.Models;

namespace VcbRateCollector.Services;

public class VietcombankService: IVietcombankService
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private const string Url = "https://portal.vietcombank.com.vn/Usercontrols/TVPortal.TyGia/pXML.aspx";

    public async Task<ExchangeRate?> GetRateAsync()
    {
        // Không cần try-catch ở đây vì PolicyWrap ở tầng ngoài sẽ bắt lỗi
        // Không cần dùng 'using var client' để tránh socket exhaustion 

        var xml = await _httpClient.GetStringAsync(Url); // Lệnh này sẽ được HttpRetry bảo vệ 
        var doc = XDocument.Parse(xml);  

        var dateStr = doc.Root?.Attribute("DateTime")?.Value;
        if (!DateTime.TryParse(dateStr, out var rateDate)) return null;

        var usd = doc.Descendants("Exrate")
            .FirstOrDefault(x => x.Attribute("CurrencyCode")?.Value == "USD");

        if (usd == null) return null; 

        return new ExchangeRate
        {   
            Buy = decimal.Parse(usd.Attribute("Buy")!.Value, System.Globalization.CultureInfo.InvariantCulture), 
            Transfer = decimal.Parse(usd.Attribute("Transfer")!.Value, System.Globalization.CultureInfo.InvariantCulture), 
            Sell = decimal.Parse(usd.Attribute("Sell")!.Value, System.Globalization.CultureInfo.InvariantCulture), 
            RateDate = rateDate 
        };
    }

}
