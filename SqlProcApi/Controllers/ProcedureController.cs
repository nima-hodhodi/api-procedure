using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlProcApi.Models;
using SqlProcApi.Services;

namespace SqlProcApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]  // همه endpoint ها نیاز به JWT دارن
public class ProcedureController : ControllerBase
{
    private readonly ISqlService _sqlService;
    private readonly ILogger<ProcedureController> _logger;

    // لیست سفید Procedure هایی که مجاز به اجرا هستن (امنیت بیشتر)
    private static readonly HashSet<string> _allowedProcedures = new(StringComparer.OrdinalIgnoreCase)
    {
        "sp_GetEmployees",
        // هر procedure جدیدی رو اینجا اضافه کن
    };

    public ProcedureController(ISqlService sqlService, ILogger<ProcedureController> logger)
    {
        _sqlService = sqlService;
        _logger = logger;
    }

    /// <summary>
    /// اجرای یک Stored Procedure
    /// فقط نیاز داری اسم procedure و پارامترها رو بدی
    /// </summary>
    [HttpPost("execute")]
    public async Task<IActionResult> Execute(
        [FromBody] ProcedureRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.ProcedureName))
            return BadRequest(ApiResponse<object>.Fail("نام Procedure نمی‌تواند خالی باشد."));

        // بررسی لیست سفید
        if (!_allowedProcedures.Contains(request.ProcedureName))
        {
            _logger.LogWarning("Blocked attempt to execute: {Proc}", request.ProcedureName);
            return Forbid();
        }

        try
        {
            var data = await _sqlService.ExecuteProcedureAsync(
                request.ProcedureName,
                request.Parameters,
                ct);

            return Ok(ApiResponse<List<Dictionary<string, object?>>>.Ok(data, data.Count));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing procedure {Proc}", request.ProcedureName);
            return StatusCode(500, ApiResponse<object>.Fail($"خطا در اجرای Procedure: {ex.Message}"));
        }
    }

    /// <summary>لیست Procedure های مجاز</summary>
    [HttpGet("allowed")]
    public IActionResult GetAllowed() =>
        Ok(ApiResponse<IEnumerable<string>>.Ok(_allowedProcedures));
}
