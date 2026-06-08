namespace KtD_Lab_2.Models;

public class MessageStatus
{
    public int Id { get; set; }
    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Status { get; set; } = "Sent";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}