using CompanyAPP.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyAPP.Controllers.Api;

[Route("api/audit-logs")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AuditLogsController : ControllerBase
{
    private readonly CompanyAppContext _context;
    public AuditLogsController(CompanyAppContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetLogs()
    {
        // 抓取最新的 100 筆，使用 UtcNow 存檔的資料
        var logs = await _context.AuditLogs
            .Where(x => !x.EntityName.StartsWith("Identity"))
            .Where(x => x.Changes == null || !x.Changes.StartsWith("{"))
            .OrderByDescending(x => x.Timestamp)
            .Take(100)
            .ToListAsync();
        return Ok(logs);
    }
}