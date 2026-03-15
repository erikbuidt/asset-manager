namespace AssetManagerAPI.Model;

public class User : Base
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole UserRole { get; set; }
    
    
    //Navigation Properties
    public List<Asset> AssignedAssets { get; set; } = new();
    public List<RequestTicket> RequestTickets { get; set; } = new();
    
    
}

public enum UserRole
{
    Admin = 1,
    Manager = 2,
    Employee = 3
}