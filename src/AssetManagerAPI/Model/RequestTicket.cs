namespace AssetManagerAPI.Model;

public class RequestTicket : Base
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    //Navigation Properties
    public User Requester { get; set; } = null!; //means it’s required but initialized later (avoids compiler warnings).
    public int RequesterId { get; set; }
    
    
    //Navigation Properties
    public int? AssetId { get; set; }
    public Asset? Asset { get; set; }
    
    public TicketStatus Status { get; set; } = TicketStatus.Pending;
    public string? AdminNote { get; set; }
    
}

public enum TicketStatus
{
    Pending = 1,    // Chờ duyệt
    Approved = 2,   // Đã duyệt
    Rejected = 3,   // Từ chối
    Completed = 4   // Đã bàn giao xong
}