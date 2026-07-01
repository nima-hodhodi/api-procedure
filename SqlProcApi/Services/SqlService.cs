using Microsoft.Data.SqlClient;
using System.Data;

namespace SqlProcApi.Services;

public interface ISqlService
{
    /// <summary>
    /// هر Stored Procedure رو با پارامترهای دلخواه اجرا می‌کنه
    /// و نتیجه رو به صورت لیستی از Dictionary برمی‌گردونه
    /// </summary>
    Task<List<Dictionary<string, object?>>> ExecuteProcedureAsync(
        string procedureName,
        Dictionary<string, object?>? parameters = null,
        CancellationToken ct = default);
}

public class SqlService : ISqlService
{
    private readonly string _connectionString;
    private readonly ILogger<SqlService> _logger;

    public SqlService(IConfiguration config, ILogger<SqlService> logger)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");
        _logger = logger;
    }

    public async Task<List<Dictionary<string, object?>>> ExecuteProcedureAsync(
        string procedureName,
        Dictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var results = new List<Dictionary<string, object?>>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(procedureName, conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };

        // اضافه کردن پارامترها به صورت خودکار
        if (parameters != null)
        {
            foreach (var (key, value) in parameters)
            {
                var param = cmd.Parameters.AddWithValue($"@{key.TrimStart('@')}", value ?? DBNull.Value);
                _logger.LogDebug("Param: @{Key} = {Value}", key, value);
            }
        }

        _logger.LogInformation("Executing procedure: {Proc} with {Count} params",
            procedureName, parameters?.Count ?? 0);

        await conn.OpenAsync(ct);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var colName = reader.GetName(i);
                var colValue = reader.IsDBNull(i) ? null : reader.GetValue(i);
                row[colName] = colValue;
            }
            results.Add(row);
        }

        _logger.LogInformation("Procedure {Proc} returned {Count} rows", procedureName, results.Count);
        return results;
    }
}
