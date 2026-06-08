namespace KtD_Lab_2.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
}