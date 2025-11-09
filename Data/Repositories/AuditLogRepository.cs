namespace PILOTWeb.Data.Repositories
{
  using Dapper;

  using PILOTWeb.Data;
  using PILOTWeb.Models;

  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Linq;
  using System.Reflection;
  using System.Text.Json;
  using System.Threading.Tasks;

  public class AuditLogRepository
  {
    private readonly IDbConnectionFactory _db;

    public AuditLogRepository(IDbConnectionFactory db) => _db = db;

    /// <summary>
    /// Simple insert (keeps previous behavior).
    /// </summary>
    public async Task<int> InsertAsync(AuditLog log)
    {
      using var conn = _db.CreateConnection();
      const string sql = @"
        INSERT INTO dbo.AuditLog (TableName, RecordId, ActionType, ChangedBy, ChangedDate, Details)
        VALUES (@TableName, @RecordId, @ActionType, @ChangedBy, SYSUTCDATETIME(), @Details);
        SELECT CAST(SCOPE_IDENTITY() as int);";
      return await conn.QuerySingleAsync<int>(sql, log);
    }

    /// <summary>
    /// Insert a detailed audit entry by comparing before and after objects.
    /// </summary>
    public async Task<int> InsertChangeAsync<T>(string tableName, int? recordId, string actionType, string changedBy, T before, T after)
    {
      var details = BuildChangeDetails(before, after);
      var log = new AuditLog
      {
        TableName = tableName,
        RecordId = recordId,
        ActionType = actionType,
        ChangedBy = changedBy,
        Details = details
      };

      return await InsertAsync(log);
    }

    /// <summary>
    /// Retrieve audit logs, newest first. Limit optional.
    /// </summary>
    public async Task<IEnumerable<AuditLog>> GetAllAsync(int? take = 1000)
    {
      using var conn = _db.CreateConnection();
      var sql = @"SELECT TOP(@Top) Id, TableName, RecordId, ActionType, ChangedBy, ChangedDate, Details FROM dbo.AuditLog
                  ORDER BY ChangedDate DESC";
      var top = take ?? 1000;
      return await conn.QueryAsync<AuditLog>(sql, new { Top = top });
    }

    private string BuildChangeDetails<T>(T before, T after)
    {
      var meta = new
      {
        timestampUtc = DateTime.UtcNow,
        beforeExists = before != null,
        afterExists = after != null
      };

      if (before == null && after == null)
      {
        var payloadEmpty = new { meta, changes = Array.Empty<object>() };
        return JsonSerializer.Serialize(payloadEmpty);
      }

      var beforeDict = ToPropertyDictionary(before);
      var afterDict = ToPropertyDictionary(after);

      var allKeys = new HashSet<string>(beforeDict.Keys, StringComparer.OrdinalIgnoreCase);
      foreach (var k in afterDict.Keys) allKeys.Add(k);

      var changes = new List<object>();

      foreach (var key in allKeys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
      {
        beforeDict.TryGetValue(key, out var bVal);
        afterDict.TryGetValue(key, out var aVal);

        if (AreEqualForAudit(bVal, aVal)) continue;

        changes.Add(new
        {
          property = key,
          before = bVal,
          after = aVal
        });
      }

      var payload = new { meta, changes };
      return JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = false });
    }

    private IDictionary<string, object?> ToPropertyDictionary<T>(T obj)
    {
      var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
      if (obj == null) return dict;

      var type = obj.GetType();
      var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                      .Where(p => p.CanRead);

      foreach (var p in props)
      {
        if (string.Equals(p.Name, "UpdatedDate", StringComparison.OrdinalIgnoreCase)) continue;
        if (string.Equals(p.Name, "UpdatedBy", StringComparison.OrdinalIgnoreCase)) continue;

        var val = SafeGetPropertyValue(obj, p);
        dict[p.Name] = NormalizeValueForJson(val);
      }

      return dict;
    }

    private object? SafeGetPropertyValue(object obj, PropertyInfo prop)
    {
      try { return prop.GetValue(obj); }
      catch { return null; }
    }

    private object? NormalizeValueForJson(object? value)
    {
      if (value == null) return null;

      var t = value.GetType();

      if (t.IsPrimitive || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime) || t == typeof(Guid) || t == typeof(DateTimeOffset))
        return value;

      if (t.IsEnum) return value.ToString();

      try
      {
        return JsonSerializer.Serialize(value);
      }
      catch
      {
        return value.ToString();
      }
    }

    private bool AreEqualForAudit(object? a, object? b)
    {
      if (a == null && b == null) return true;
      if (a == null || b == null) return false;

      if (IsNumber(a) && IsNumber(b))
      {
        try
        {
          var da = Convert.ToDecimal(a);
          var db = Convert.ToDecimal(b);
          return da == db;
        }
        catch { }
      }

      if (a is DateTime daT && b is DateTime dbT) return daT == dbT;
      if (a is DateTimeOffset daO && b is DateTimeOffset dbO) return daO == dbO;

      var sa = a.ToString()?.Trim();
      var sb = b.ToString()?.Trim();
      return string.Equals(sa, sb, StringComparison.Ordinal);
    }

    private bool IsNumber(object o)
    {
      return o is sbyte || o is byte || o is short || o is ushort ||
             o is int || o is uint || o is long || o is ulong ||
             o is float || o is double || o is decimal;
    }
  }
}
