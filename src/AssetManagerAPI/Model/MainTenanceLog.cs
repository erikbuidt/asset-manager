namespace AssetManagerAPI.Model;

public class MainTenanceLog : Base
{
  public int AssetId { get; set; }
  public Asset Asset { get; set; } = null!;
  public string Description { get; set; } = string.Empty;
  public DateTime MaintenanceDate { get; set; }
  public decimal Cost { get; set; }
  public string PerformedBy { get; set; } = string.Empty;
}