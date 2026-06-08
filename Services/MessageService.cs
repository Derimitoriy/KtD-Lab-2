using KtD_Lab_2.Data;
using KtD_Lab_2.Models;
using Microsoft.EntityFrameworkCore;

namespace KtD_Lab_2.Services;

public class MessageService : IMessageService
{
    private readonly MessengerDbContext _db;

    public MessageService(MessengerDbContext db) => _db = db;

    public async Task<Message> SendMessageAsync(int conversationId, int senderId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст повідомлення не може бути порожнім.");

        var conversation = await _db.Conversations
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == conversationId);

        if (conversation == null)
            throw new ArgumentException("Розмова не знайдена.");

        var sender = await _db.Users.FindAsync(senderId);
        if (sender == null)
            throw new ArgumentException("Відправник не знайдений.");

        if (!conversation.Participants.Any(p => p.Id == senderId))
            throw new ArgumentException("Відправник не є учасником цієї розмови.");

        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = senderId,
            Text = text,
            CreatedAt = DateTime.UtcNow
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        foreach (var participant in conversation.Participants)
        {
            var status = new MessageStatus
            {
                MessageId = message.Id,
                UserId = participant.Id,
                Status = "Sent",
                UpdatedAt = DateTime.UtcNow
            };
            _db.MessageStatuses.Add(status);
        }

        await _db.SaveChangesAsync();
        return message;
    }

    public async Task<List<Message>> GetMessagesAsync(int conversationId, int? userId = null)
    {
        var query = _db.Messages
            .Where(m => m.ConversationId == conversationId)
            .Include(m => m.Sender)
            .Include(m => m.Statuses)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(m => m.Statuses.Any(s => s.UserId == userId.Value));

        return await query.OrderBy(m => m.CreatedAt).ToListAsync();
    }

    public async Task UpdateMessageStatusAsync(int messageId, int userId, string status)
    {
        var allowedStatuses = new[] { "Sent", "Delivered", "Read" };
        if (!allowedStatuses.Contains(status))
            throw new ArgumentException($"Статус має бути одним з: {string.Join(", ", allowedStatuses)}.");

        var messageStatus = await _db.MessageStatuses
            .FirstOrDefaultAsync(ms => ms.MessageId == messageId && ms.UserId == userId);

        if (messageStatus == null)
            throw new ArgumentException("Запис статусу не знайдено.");

        messageStatus.Status = status;
        messageStatus.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}