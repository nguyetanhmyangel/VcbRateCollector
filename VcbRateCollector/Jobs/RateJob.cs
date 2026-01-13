using Serilog;
using VcbRateCollector.Repositories;
using VcbRateCollector.Services;
using VcbUsdRateCollector.Infrastructure;

namespace VcbRateCollector.Jobs;

public class RateJob
{
    private readonly IVietcombankService _vcbService;
    private readonly IRateRepository _repo;

    public RateJob(IVietcombankService vcbService, IRateRepository repo)
    {
        _vcbService = vcbService;
        _repo = repo;
    }

    public async Task RunAsync()
    {
        // Sử dụng PolicyWrap để bao bọc toàn bộ quy trình 
        await RetryPolicies.GetCombinedPolicy().ExecuteAsync(async () =>
        {
            Log.Information("Bắt đầu lấy dữ liệu tỷ giá...");

            // 1. Lấy dữ liệu (Đã được bảo vệ bởi HttpRetry trong Wrap) 
            var rate = await _vcbService.GetRateAsync();
            if (rate == null) throw new Exception("Dữ liệu XML trống hoặc không hợp lệ");

            // 2. Lưu DB (Đã được bảo vệ bởi SqlRetry trong Wrap)
            await _repo.UpsertAsync(rate);

            Log.Information("✔ Hoàn thành cập nhật tỷ giá USD: {Date}", rate.RateDate); 
        });
    }
}
