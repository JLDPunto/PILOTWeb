namespace PILOTWeb.Models
{
  public class FunctionSkills
  {
    public int Id { get; set; }
    public string BusinessUnit { get; set; }
    public string Function { get; set; }
    public int? SortOrder { get; set; }
    public string CoreSkill { get; set; }
    public string TechnicalSkills { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string UpdatedBy { get; set; }
    public bool IsActive { get; set; } = true;
  }
}
