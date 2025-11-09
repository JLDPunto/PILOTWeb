namespace PILOTWeb.Data.Repositories
{
  using Dapper;

  using PILOTWeb.Data;
  using PILOTWeb.Models;

  using System.Collections.Generic;
  using System.Threading.Tasks;

  public class RTXBehaviorRepository
  {
    private readonly IDbConnectionFactory _db;
    private readonly AuditLogRepository _audit;

    public RTXBehaviorRepository(IDbConnectionFactory db, AuditLogRepository audit)
    {
      _db = db;
      _audit = audit;
    }

    public async Task<IEnumerable<RTXBehavior>> GetAllAsync()
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.RTXBehavior ORDER BY SortOrder, Id";

      return await conn.QueryAsync<RTXBehavior>(sql);
    }

    public async Task<RTXBehavior> GetByIdAsync(int id)
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.RTXBehavior WHERE Id = @Id";

      return await conn.QueryFirstOrDefaultAsync<RTXBehavior>(sql, new { Id = id });
    }

    public async Task<int> InsertAsync(RTXBehavior entity, string changedBy)
    {
      using var conn = _db.CreateConnection();
      const string sql = @"
        INSERT INTO dbo.RTXBehavior (BusinessUnit, [Function], RtxValues, RtxBehavior, SortOrder, SubBehavior, UpdatedBy, UpdatedDate, IsActive)
        VALUES (@BusinessUnit, @Function, @RtxValues, @RtxBehavior, @SortOrder, @SubBehavior, @UpdatedBy, SYSUTCDATETIME(), 1);
        SELECT CAST(SCOPE_IDENTITY() as int);";

      var newId = await conn.QuerySingleAsync<int>(sql, new
      {
        entity.BusinessUnit,
        entity.Function,
        entity.RtxValues,
        entity.RtxBehavior,
        entity.SortOrder,
        entity.SubBehavior,
        UpdatedBy = changedBy
      });

      // Fetch inserted record and write detailed audit (before = null)
      var after = await GetByIdAsync(newId);
      await _audit.InsertChangeAsync(nameof(RTXBehavior), newId, "Insert", changedBy, before: (RTXBehavior)null, after: after);

      return newId;
    }

    public async Task<int> UpdateAsync(RTXBehavior entity, string changedBy)
    {
      // fetch before snapshot
      var before = await GetByIdAsync(entity.Id);

      using var conn = _db.CreateConnection();
      const string sql = @"
        UPDATE dbo.RTXBehavior
        SET BusinessUnit=@BusinessUnit, [Function]=@Function, RtxValues=@RtxValues,
            RtxBehavior=@RtxBehavior, SortOrder=@SortOrder, SubBehavior=@SubBehavior,
            UpdatedBy=@UpdatedBy, UpdatedDate=SYSUTCDATETIME()
        WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new
      {
        entity.BusinessUnit,
        entity.Function,
        entity.RtxValues,
        entity.RtxBehavior,
        entity.SortOrder,
        entity.SubBehavior,
        UpdatedBy = changedBy,
        entity.Id
      });

      // fetch after snapshot and log change details
      var after = await GetByIdAsync(entity.Id);
      await _audit.InsertChangeAsync(nameof(RTXBehavior), entity.Id, "Update", changedBy, before, after);

      return rows;
    }

    public async Task<int> ToggleActiveAsync(int id, bool isActive, string changedBy)
    {
      // fetch before snapshot
      var before = await GetByIdAsync(id);

      using var conn = _db.CreateConnection();
      const string sql = @"
        UPDATE dbo.RTXBehavior
        SET IsActive=@IsActive, UpdatedBy=@UpdatedBy, UpdatedDate=SYSUTCDATETIME()
        WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new { IsActive = isActive ? 1 : 0, UpdatedBy = changedBy, Id = id });

      // fetch after snapshot and log enable/disable with diffs
      var after = await GetByIdAsync(id);
      var action = isActive ? "Enable" : "Disable";
      await _audit.InsertChangeAsync(nameof(RTXBehavior), id, action, changedBy, before, after);

      return rows;
    }
  }
}
