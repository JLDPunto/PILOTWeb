namespace PILOTWeb.ViewModels
{
  using PILOTWeb.Models;

  public class DataManagerViewModel
  {
    public List<RTXBehavior> RTXBehaviors { get; set; } = new();
    public List<FunctionSkills> FunctionSkills { get; set; } = new();
    public List<RatingLevels> RatingLevels { get; set; } = new();
  }
}
