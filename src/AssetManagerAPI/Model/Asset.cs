namespace AssetManagerAPI.Model;

public enum AssetStatus
{
  Pending,
  Available,
  Rented,
  Maintenance
}


public class Asset : Base
{
  public string Name { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public string Type { get; set; } = string.Empty;
  public decimal Price { get; set; }
  public string SerialNumber { get; set; } = string.Empty;
  public AssetStatus Status { get; set; }

  //Navigation Properties
  public User? AssignedUser { get; set; }
  public int AssignedUserId { get; set; }
  public List<RequestTicket> RequestTickets { get; set; } = new();
  public List<MainTenanceLog> MainTenanceLogs { get; set; } = new();

}