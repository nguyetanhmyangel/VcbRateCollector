using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using VcbRateCollector.Models;

namespace VcbRateCollector.Repositories;

public class RateRepository: IRateRepository
{
    private readonly string _connectionString;

    public RateRepository(string connectionString)
    {
        _connectionString = connectionString; 
    }

    // Phương thức dùng chung để lấy kết nối
    private IDbConnection GetConnection() => new SqlConnection(_connectionString);

    public static class SqlQueries
    {
        public const string UpsertSql = @"
        MERGE VcbRate WITH (HOLDLOCK) AS t
        USING (SELECT @CurrencyCode AS CurrencyCode, @RateDate AS RateDate) s
        ON t.CurrencyCode = s.CurrencyCode AND t.RateDate = s.RateDate
        WHEN NOT MATCHED THEN
            INSERT (CurrencyCode, Buy, Transfer, Sell, RateDate)
            VALUES (@CurrencyCode, @Buy, @Transfer, @Sell, @RateDate);";
    }

    public async Task UpsertAsync(ExchangeRate rate)
    {
        using var db = GetConnection();

        await db.ExecuteAsync(SqlQueries.UpsertSql, rate);
    }

    public async Task UpsertWithTransactionAsync(ExchangeRate rate)
    {
        using var db = (SqlConnection)GetConnection();
        await db.OpenAsync(); // Cần mở trước khi tạo Transaction
        using var trans = await db.BeginTransactionAsync();

        try
        {
            await db.ExecuteAsync(SqlQueries.UpsertSql, rate, trans);
            await trans.CommitAsync();
        }
        catch
        {
            await trans.RollbackAsync();
            throw;
        }
    }

}
