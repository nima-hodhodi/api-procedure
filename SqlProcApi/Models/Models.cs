namespace SqlProcApi.Models;

// ── درخواست login ──────────────────────────────────────────
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

// ── درخواست اجرای Stored Procedure ────────────────────────
/// <summary>
/// برای هر Procedure کافیه اسمش رو بدی + پارامترها (اختیاری)
/// </summary>
public class ProcedureRequest
{
    /// <summary>نام Stored Procedure — مثلاً sp_GetEmployees</summary>
    public string ProcedureName { get; set; } = string.Empty;

    /// <summary>
    /// پارامترها به صورت key/value
    /// مثال: { "Department": "IT", "MinSalary": 80000 }
    /// اگه پارامتر نداری خالی بذار یا null
    /// </summary>
    public Dictionary<string, object?>? Parameters { get; set; }
}

// ── پاسخ یکپارچه ───────────────────────────────────────────
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public int? RowCount { get; set; }

    public static ApiResponse<T> Ok(T data, int rowCount = 0) =>
        new() { Success = true, Data = data, RowCount = rowCount };

    public static ApiResponse<T> Fail(string message) =>
        new() { Success = false, Message = message };
}

// ── تنظیمات JWT از appsettings ─────────────────────────────
public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}

public class UserConfig
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
