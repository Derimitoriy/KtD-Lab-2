using KtD_Lab_2.Models;

namespace KtD_Lab_2.Services;

public interface IMessageService
{
    Task<Message> SendMessageAsync(int conversationId, int senderId, string text);
    Task<List<Message>> GetMessagesAsync(int conversationId, int? userId = null);
    Task UpdateMessageStatusAsync(int messageId, int userId, string status);
}