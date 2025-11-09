namespace PILOTWeb.Controllers
{
  using Microsoft.AspNetCore.Mvc;

  using PILOTWeb.Data.Repositories;
  using PILOTWeb.Models;

  [Route("api/[controller]")]
  [ApiController]
  public class ApiController : ControllerBase
  {
    private readonly RTXBehaviorRepository _rtxRepo;
    private readonly FunctionSkillsRepository _fsRepo;
    private readonly RatingLevelsRepository _rlRepo;

    public ApiController(RTXBehaviorRepository rtxRepo, FunctionSkillsRepository fsRepo, RatingLevelsRepository rlRepo)
    {
      _rtxRepo = rtxRepo; _fsRepo = fsRepo; _rlRepo = rlRepo;
    }

    [HttpGet("lookups")]
    public async Task<IActionResult> Lookups([FromQuery] string table = "")
    {
      // Collect distinct BusinessUnit and Function from all tables for simplicity
      var rtx = await _rtxRepo.GetAllAsync();
      var fs = await _fsRepo.GetAllAsync();

      var businessUnits = rtx.Select(r => r.BusinessUnit)
                             .Concat(fs.Select(f => f.BusinessUnit))
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .Distinct()
                             .OrderBy(s => s)
                             .ToList();

      var functions = rtx.Select(r => r.Function)
                         .Concat(fs.Select(f => f.Function))
                         .Where(s => !string.IsNullOrWhiteSpace(s))
                         .Distinct()
                         .OrderBy(s => s)
                         .ToList();

      // Per-table extras
      var extras = new List<string>();
      if (table?.Equals(nameof(RTXBehavior), StringComparison.OrdinalIgnoreCase) == true)
        extras = rtx.Select(x => x.RtxValues).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList();
      else if (table?.Equals(nameof(FunctionSkills), StringComparison.OrdinalIgnoreCase) == true)
        extras = fs.Select(x => x.CoreSkill).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList();
      else if (table?.Equals(nameof(RatingLevels), StringComparison.OrdinalIgnoreCase) == true)
      {
        var rl = await _rlRepo.GetAllAsync();
        extras = rl.Select(x => x.LevelName).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList();
      }

      return Ok(new { businessUnits, functions, extras });
    }

    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] string table)
    {
      if (string.Equals(table, nameof(RTXBehavior), StringComparison.OrdinalIgnoreCase))
        return Ok(await _rtxRepo.GetAllAsync());
      if (string.Equals(table, nameof(FunctionSkills), StringComparison.OrdinalIgnoreCase))
        return Ok(await _fsRepo.GetAllAsync());
      if (string.Equals(table, nameof(RatingLevels), StringComparison.OrdinalIgnoreCase))
        return Ok(await _rlRepo.GetAllAsync());
      return BadRequest(new { success = false, message = "Unknown table" });
    }

    [HttpGet("get")]
    public async Task<IActionResult> Get([FromQuery] string table, [FromQuery] int id)
    {
      if (string.Equals(table, nameof(RTXBehavior), StringComparison.OrdinalIgnoreCase))
        return Ok(await _rtxRepo.GetByIdAsync(id));
      if (string.Equals(table, nameof(FunctionSkills), StringComparison.OrdinalIgnoreCase))
        return Ok(await _fsRepo.GetByIdAsync(id));
      if (string.Equals(table, nameof(RatingLevels), StringComparison.OrdinalIgnoreCase))
        return Ok(await _rlRepo.GetByIdAsync(id));
      return BadRequest(new { success = false, message = "Unknown table" });
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromForm] string table, [FromForm] int Id, [FromForm] string ChangedBy,
                                          [FromForm] string BusinessUnit, [FromForm] string Function,
                                          [FromForm] int? SortOrder, [FromForm] string CoreSkill,
                                          [FromForm] string TechnicalSkills, [FromForm] string RtxValues,
                                          [FromForm] string RtxBehavior, [FromForm] string SubBehavior,
                                          [FromForm] string LevelName, [FromForm] string LevelShortCode,
                                          [FromForm] decimal? ScoreWeight)
    {
      if (string.Equals(table, nameof(RTXBehavior), StringComparison.OrdinalIgnoreCase))
      {
        var entity = new RTXBehavior
        {
          Id = Id,
          BusinessUnit = BusinessUnit,
          Function = Function,
          RtxValues = RtxValues,
          RtxBehavior = RtxBehavior,
          SortOrder = SortOrder,
          SubBehavior = SubBehavior
        };
        if (Id == 0)
        {
          var newId = await _rtxRepo.InsertAsync(entity, ChangedBy ?? "system");
          var saved = await _rtxRepo.GetByIdAsync(newId);
          return Ok(new { success = true, data = saved, created = true });
        }
        else
        {
          await _rtxRepo.UpdateAsync(entity, ChangedBy ?? "system");
          var saved = await _rtxRepo.GetByIdAsync(entity.Id);
          return Ok(new { success = true, data = saved, created = false });
        }
      }

      if (string.Equals(table, nameof(FunctionSkills), StringComparison.OrdinalIgnoreCase))
      {
        var entity = new FunctionSkills
        {
          Id = Id,
          BusinessUnit = BusinessUnit,
          Function = Function,
          SortOrder = SortOrder,
          CoreSkill = CoreSkill,
          TechnicalSkills = TechnicalSkills
        };
        if (Id == 0)
        {
          var newId = await _fsRepo.InsertAsync(entity, ChangedBy ?? "system");
          var saved = await _fsRepo.GetByIdAsync(newId);
          return Ok(new { success = true, data = saved, created = true });
        }
        else
        {
          await _fsRepo.UpdateAsync(entity, ChangedBy ?? "system");
          var saved = await _fsRepo.GetByIdAsync(entity.Id);
          return Ok(new { success = true, data = saved, created = false });
        }
      }

      if (string.Equals(table, nameof(RatingLevels), StringComparison.OrdinalIgnoreCase))
      {
        var entity = new RatingLevels
        {
          Id = Id,
          SortOrder = SortOrder,
          LevelName = LevelName,
          LevelShortCode = LevelShortCode,
          ScoreWeight = ScoreWeight
        };
        if (Id == 0)
        {
          var newId = await _rlRepo.InsertAsync(entity, ChangedBy ?? "system");
          var saved = await _rlRepo.GetByIdAsync(newId);
          return Ok(new { success = true, data = saved, created = true });
        }
        else
        {
          await _rlRepo.UpdateAsync(entity, ChangedBy ?? "system");
          var saved = await _rlRepo.GetByIdAsync(entity.Id);
          return Ok(new { success = true, data = saved, created = false });
        }
      }

      return BadRequest(new { success = false, message = "Unknown table" });
    }

    [HttpPost("toggle")]
    public async Task<IActionResult> Toggle([FromForm] string table, [FromForm] int id, [FromForm] bool isActive, [FromForm] string changedBy)
    {
      if (string.Equals(table, nameof(RTXBehavior), StringComparison.OrdinalIgnoreCase))
      {
        await _rtxRepo.ToggleActiveAsync(id, isActive, changedBy ?? "system");
        var saved = await _rtxRepo.GetByIdAsync(id);
        return Ok(new { success = true, data = saved });
      }
      if (string.Equals(table, nameof(FunctionSkills), StringComparison.OrdinalIgnoreCase))
      {
        await _fsRepo.ToggleActiveAsync(id, isActive, changedBy ?? "system");
        var saved = await _fsRepo.GetByIdAsync(id);
        return Ok(new { success = true, data = saved });
      }
      if (string.Equals(table, nameof(RatingLevels), StringComparison.OrdinalIgnoreCase))
      {
        await _rlRepo.ToggleActiveAsync(id, isActive, changedBy ?? "system");
        var saved = await _rlRepo.GetByIdAsync(id);
        return Ok(new { success = true, data = saved });
      }

      return BadRequest(new { success = false, message = "Unknown table" });
    }
  }
}
