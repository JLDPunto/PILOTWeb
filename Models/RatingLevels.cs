namespace PILOTWeb.Models
{
  public class RatingLevels
  {
    public int Id { get; set; }
    public int? SortOrder { get; set; }
    public string LevelName { get; set; }
    public string LevelShortCode { get; set; }
    public decimal? ScoreWeight { get; set; }
    public bool IsActive { get; set; } = true;
  }
}
