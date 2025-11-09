namespace PILOTWeb.Data.Repositories
{
  using Dapper;

  using PILOTWeb.Data;
  using PILOTWeb.Models;

  using System.Collections.Generic;
  using System.Threading.Tasks;

  public class FunctionSkillsRepository
  {
    private readonly IDbConnectionFactory _db;
    private readonly AuditLogRepository _audit;

    public FunctionSkillsRepository(IDbConnectionFactory db, AuditLogRepository audit)
    {
      _db = db;
      _audit = audit;
    }

    public async Task<IEnumerable<FunctionSkills>> GetAllAsync()
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.FunctionSkills ORDER BY SortOrder, Id";
      return await conn.QueryAsync<FunctionSkills>(sql);
    }

    public async Task<FunctionSkills> GetByIdAsync(int id)
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.FunctionSkills WHERE Id = @Id";
      return await conn.QueryFirstOrDefaultAsync<FunctionSkills>(sql, new { Id = id });
    }

    public async Task<int> InsertAsync(FunctionSkills entity, string changedBy)
    {
      using var conn = _db.CreateConnection();
      const string sql = @"
        INSERT INTO dbo.FunctionSkills (BusinessUnit, [Function], SortOrder, CoreSkill, TechnicalSkills, UpdatedBy, UpdatedDate, IsActive)
        VALUES (@BusinessUnit, @Function, @SortOrder, @CoreSkill, @TechnicalSkills, @UpdatedBy, SYSUTCDATETIME(), 1);
        SELECT CAST(SCOPE_IDENTITY() as int);";

      var newId = await conn.QuerySingleAsync<int>(sql, new
      {
        entity.BusinessUnit,
        entity.Function,
        entity.SortOrder,
        entity.CoreSkill,
        entity.TechnicalSkills,
        UpdatedBy = changedBy
      });

      var after = await GetByIdAsync(newId);
      await _audit.InsertChangeAsync(nameof(FunctionSkills), newId, "Insert", changedBy, before: (FunctionSkills)null, after: after);

      return newId;
    }

    public async Task<int> UpdateAsync(FunctionSkills entity, string changedBy)
    {
      var before = await GetByIdAsync(entity.Id);

      using var conn = _db.CreateConnection();
      const string sql = @"
        UPDATE dbo.FunctionSkills
        SET BusinessUnit=@BusinessUnit, [Function]=@Function, SortOrder=@SortOrder,
            CoreSkill=@CoreSkill, TechnicalSkills=@TechnicalSkills,
            UpdatedBy=@UpdatedBy, UpdatedDate=SYSUTCDATETIME()
        WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new
      {
        entity.BusinessUnit,
        entity.Function,
        entity.SortOrder,
        entity.CoreSkill,
        entity.TechnicalSkills,
        UpdatedBy = changedBy,
        entity.Id
      });

      var after = await GetByIdAsync(entity.Id);
      await _audit.InsertChangeAsync(nameof(FunctionSkills), entity.Id, "Update", changedBy, before, after);

      return rows;
    }

    public async Task<int> ToggleActiveAsync(int id, bool isActive, string changedBy)
    {
      var before = await GetByIdAsync(id);

      using var conn = _db.CreateConnection();
      const string sql = @"
        UPDATE dbo.FunctionSkills
        SET IsActive=@IsActive, UpdatedBy=@UpdatedBy, UpdatedDate=SYSUTCDATETIME()
        WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new
      {
        IsActive = isActive ? 1 : 0,
        UpdatedBy = changedBy,
        Id = id
      });

      var after = await GetByIdAsync(id);
      var action = isActive ? "Enable" : "Disable";
      await _audit.InsertChangeAsync(nameof(FunctionSkills), id, action, changedBy, before, after);

      return rows;
    }
  }
}
