using System.Text.Json.Serialization;

namespace PILOTWeb.Models
{
  public class AuditLog
  {
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("tableName")]
    public string TableName { get; set; } = string.Empty;

    [JsonPropertyName("recordId")]
    public int? RecordId { get; set; }

    [JsonPropertyName("actionType")]
    public string? ActionType { get; set; }

    [JsonPropertyName("changedBy")]
    public string? ChangedBy { get; set; }

    [JsonPropertyName("changedDate")]
    public DateTime ChangedDate { get; set; }

    [JsonPropertyName("details")]
    public string? Details { get; set; }
  }
}
