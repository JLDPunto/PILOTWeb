using Microsoft.AspNetCore.Mvc;

using PILOTWeb.Data.Repositories;

using System.Text.Json;

namespace PILOTWeb.Controllers
{
  public class ReportsController : Controller
  {
    private readonly AuditLogRepository _auditRepo;

    public ReportsController(AuditLogRepository auditRepo)
    {
      _auditRepo = auditRepo;
    }

    public IActionResult Index() => View();

    /// <summary>
    /// Return logs (server-side filtering and optional top)
    /// Query params: q (search), table, actionType, from, to, top
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Logs(string q = null, string table = null, string actionType = null, string from = null, string to = null, int top = 1000)
    {
      var logs = (await _auditRepo.GetAllAsync(top)).ToList();

      if (!string.IsNullOrWhiteSpace(table))
        logs = logs.Where(x => string.Equals(x.TableName, table, System.StringComparison.OrdinalIgnoreCase)).ToList();

      if (!string.IsNullOrWhiteSpace(actionType))
        logs = logs.Where(x => x.ActionType != null && x.ActionType.Contains(actionType, System.StringComparison.OrdinalIgnoreCase)).ToList();

      if (!string.IsNullOrWhiteSpace(from) && System.DateTime.TryParse(from, out var df))
        logs = logs.Where(x => x.ChangedDate >= df).ToList();

      if (!string.IsNullOrWhiteSpace(to) && System.DateTime.TryParse(to, out var dt))
        logs = logs.Where(x => x.ChangedDate <= dt).ToList();

      if (!string.IsNullOrWhiteSpace(q))
      {
        var qLower = q.ToLowerInvariant();
        logs = logs.Where(x =>
            (x.TableName ?? "").ToLowerInvariant().Contains(qLower) ||
            (x.ActionType ?? "").ToLowerInvariant().Contains(qLower) ||
            (x.ChangedBy ?? "").ToLowerInvariant().Contains(qLower) ||
            (x.Details ?? "").ToLowerInvariant().Contains(qLower)
        ).ToList();
      }

      var result = logs.Select(x => new
      {
        id = x.Id,
        tableName = x.TableName ?? string.Empty,
        recordId = x.RecordId,
        actionType = x.ActionType ?? string.Empty,
        changedBy = x.ChangedBy ?? string.Empty,
        changedDate = x.ChangedDate.ToString("yyyy-MM-dd HH:mm:ss"),
        details = x.Details ?? string.Empty
      }).ToList();

      return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
      var all = (await _auditRepo.GetAllAsync(1000)).ToList();
      var found = all.FirstOrDefault(l => l.Id == id);
      if (found == null) return NotFound();

      object detailsObj = found.Details;
      try { detailsObj = JsonSerializer.Deserialize<object>(found.Details); }
      catch { }

      var payload = new
      {
        id = found.Id,
        tableName = found.TableName ?? string.Empty,
        recordId = found.RecordId,
        actionType = found.ActionType ?? string.Empty,
        changedBy = found.ChangedBy ?? string.Empty,
        changedDate = found.ChangedDate.ToString("yyyy-MM-dd HH:mm:ss"),
        details = detailsObj
      };

      return Json(payload);
    }
  }
}
