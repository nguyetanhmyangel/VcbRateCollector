namespace VcbRateCollector.Services;

public class CompositeAlertService: IAlertService
{
    private readonly IEnumerable<IAlertService> _alerts;

    public CompositeAlertService(IEnumerable<IAlertService> alerts)
    {
        _alerts = alerts;
    }

    public async Task SendAsync(string subject, string message)
    {
        foreach (var alert in _alerts)
        {
            await alert.SendAsync(subject, message);
        }
    }
}
