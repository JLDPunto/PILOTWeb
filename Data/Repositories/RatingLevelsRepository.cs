namespace PILOTWeb.Data.Repositories
{
  using Dapper;

  using PILOTWeb.Data;
  using PILOTWeb.Models;

  using System.Collections.Generic;
  using System.Threading.Tasks;

  public class RatingLevelsRepository
  {
    private readonly IDbConnectionFactory _db;
    private readonly AuditLogRepository _audit;

    public RatingLevelsRepository(IDbConnectionFactory db, AuditLogRepository audit)
    {
      _db = db;
      _audit = audit;
    }

    public async Task<IEnumerable<RatingLevels>> GetAllAsync()
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.RatingLevels ORDER BY SortOrder, Id";
      return await conn.QueryAsync<RatingLevels>(sql);
    }

    public async Task<RatingLevels> GetByIdAsync(int id)
    {
      using var conn = _db.CreateConnection();
      const string sql = "SELECT * FROM dbo.RatingLevels WHERE Id = @Id";
      return await conn.QueryFirstOrDefaultAsync<RatingLevels>(sql, new { Id = id });
    }

    public async Task<int> InsertAsync(RatingLevels entity, string changedBy)
    {
      using var conn = _db.CreateConnection();
      const string sql = @"
        INSERT INTO dbo.RatingLevels (SortOrder, LevelName, LevelShortCode, ScoreWeight, IsActive)
        VALUES (@SortOrder, @LevelName, @LevelShortCode, @ScoreWeight, 1);
        SELECT CAST(SCOPE_IDENTITY() as int);";

      var newId = await conn.QuerySingleAsync<int>(sql, new
      {
        entity.SortOrder,
        entity.LevelName,
        entity.LevelShortCode,
        entity.ScoreWeight
      });

      var after = await GetByIdAsync(newId);
      await _audit.InsertChangeAsync(nameof(RatingLevels), newId, "Insert", changedBy, before: (RatingLevels)null, after: after);

      return newId;
    }

    public async Task<int> UpdateAsync(RatingLevels entity, string changedBy)
    {
      var before = await GetByIdAsync(entity.Id);

      using var conn = _db.CreateConnection();
      const string sql = @"
        UPDATE dbo.RatingLevels
        SET SortOrder=@SortOrder, LevelName=@LevelName, LevelShortCode=@LevelShortCode, ScoreWeight=@ScoreWeight
        WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new
      {
        entity.SortOrder,
        entity.LevelName,
        entity.LevelShortCode,
        entity.ScoreWeight,
        entity.Id
      });

      var after = await GetByIdAsync(entity.Id);
      await _audit.InsertChangeAsync(nameof(RatingLevels), entity.Id, "Update", changedBy, before, after);

      return rows;
    }

    public async Task<int> ToggleActiveAsync(int id, bool isActive, string changedBy)
    {
      var before = await GetByIdAsync(id);

      using var conn = _db.CreateConnection();
      const string sql = "UPDATE dbo.RatingLevels SET IsActive=@IsActive WHERE Id=@Id";

      var rows = await conn.ExecuteAsync(sql, new { IsActive = isActive ? 1 : 0, Id = id });

      var after = await GetByIdAsync(id);
      var action = isActive ? "Enable" : "Disable";
      await _audit.InsertChangeAsync(nameof(RatingLevels), id, action, changedBy, before, after);

      return rows;
    }
  }
}
