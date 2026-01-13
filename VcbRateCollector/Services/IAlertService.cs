namespace VcbRateCollector.Services;

public interface IAlertService
{
    Task SendAsync(string subject, string message);
}
