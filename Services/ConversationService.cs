using KtD_Lab_2.Data;
using KtD_Lab_2.Models;
using Microsoft.EntityFrameworkCore;

namespace KtD_Lab_2.Services;

public class ConversationService : IConversationService
{
    private readonly MessengerDbContext _db;

    public ConversationService(MessengerDbContext db) => _db = db;

    public async Task<Conversation> CreateConversationAsync(string type, List<int> participantIds)
    {
        if (participantIds == null || participantIds.Count < 2)
            throw new ArgumentException("Потрібно щонайменше два учасники.");

        var users = await _db.Users.Where(u => participantIds.Contains(u.Id)).ToListAsync();
        if (users.Count != participantIds.Count)
            throw new ArgumentException("Деякі користувачі не знайдені.");

        var conversation = new Conversation
        {
            Type = type == "group" ? "group" : "direct",
            Participants = users
        };

        _db.Conversations.Add(conversation);
        await _db.SaveChangesAsync();
        return conversation;
    }

    public async Task<Conversation?> GetConversationAsync(int conversationId) =>
        await _db.Conversations
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == conversationId);
}