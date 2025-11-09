namespace PILOTWeb.Models
{
  public class RTXBehavior
  {
    public int Id { get; set; }
    public string BusinessUnit { get; set; }
    public string Function { get; set; }
    public string RtxValues { get; set; }
    public string RtxBehavior { get; set; }
    public int? SortOrder { get; set; }
    public string SubBehavior { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string UpdatedBy { get; set; }
    public bool IsActive { get; set; } = true;
  }
}
