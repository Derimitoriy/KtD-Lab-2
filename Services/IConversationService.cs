using KtD_Lab_2.Models;

namespace KtD_Lab_2.Services;

public interface IConversationService
{
    Task<Conversation> CreateConversationAsync(string type, List<int> participantIds);
    Task<Conversation?> GetConversationAsync(int conversationId);
}