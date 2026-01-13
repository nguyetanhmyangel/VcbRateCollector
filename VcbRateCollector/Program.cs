using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using VcbRateCollector.Infrastructure;
using VcbRateCollector.Jobs;
using VcbRateCollector.Repositories;
using VcbRateCollector.Services;

// Khởi tạo Logging từ Infrastructure
Logging.Init();

var services = new ServiceCollection();

#region Configuration
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

services.AddSingleton<IConfiguration>(config);
#endregion

#region Database
// Lấy Connection String trực tiếp từ appsettings.json 
var connectionString = config.GetConnectionString("Default");
#endregion

#region Repository
// Truyền connectionString vào Repository thay vì truyền DbConnection 
services.AddScoped<IRateRepository>(sp => new RateRepository(connectionString!));
# endregion

#region Services
services.AddScoped<IVietcombankService, VietcombankService>();

#endregion

#region Alert
// Đăng ký các dịch vụ cụ thể trước
services.AddScoped<EmailAlertService>();
// Sau đó đăng ký Composite và trích xuất các dịch vụ trên vào constructor
services.AddScoped<IAlertService>(sp =>
    new CompositeAlertService(new List<IAlertService>
    {
        sp.GetRequiredService<EmailAlertService>() 
    }));
#endregion

#region Job
services.AddScoped<RateJob>();
#endregion

var provider = services.BuildServiceProvider();

try
{
    using var scope = provider.CreateScope();
    var job = scope.ServiceProvider.GetRequiredService<RateJob>();

    await job.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Fatal error");
    // Gửi cảnh báo ngay lập tức khi crash 
    var alert = provider.GetRequiredService<IAlertService>();
    await alert.SendAsync("CRITICAL: VCB Job Failed", ex.Message);
    Environment.Exit(1);
}
finally
{
    Log.CloseAndFlush(); // Giải phóng tài nguyên log
}