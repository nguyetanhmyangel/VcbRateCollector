using Microsoft.Data.SqlClient;
using Polly;
using Serilog;
using Polly.Wrap;


namespace VcbUsdRateCollector.Infrastructure;

public static class RetryPolicies
{
    // Policy cho SQL: Handle lỗi kết nối DB 
    public static AsyncPolicy SqlRetry(int retryCount = 3)
        => Policy
            .Handle<SqlException>()
            .Or<TimeoutException>()
            .WaitAndRetryAsync(
                retryCount,
                retry => TimeSpan.FromSeconds(Math.Pow(2, retry)),
                (ex, ts, retry, _) => Log.Warning("SQL Retry {R} sau {S}s: {E}", retry, ts.TotalSeconds, ex.Message));

    // Policy cho HTTP: Handle lỗi mạng khi gọi API [cite: 18]
    public static AsyncPolicy HttpRetry(int retryCount = 3)
        => Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(
                retryCount,
                retry => TimeSpan.FromSeconds(retry),
                (ex, ts, retry, _) => Log.Warning("HTTP Retry {R} sau {S}s: {E}", retry, ts.TotalSeconds, ex.Message));

    // Gộp các Policy lại thành một chiến lược duy nhất
    public static AsyncPolicyWrap GetCombinedPolicy()
        => Policy.WrapAsync(SqlRetry(), HttpRetry());
}

