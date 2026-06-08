namespace KtD_Lab_2.Models;

public class Conversation
{
    public int Id { get; set; }
    public string Type { get; set; } = "direct";
    public ICollection<User> Participants { get; set; } = new List<User>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}