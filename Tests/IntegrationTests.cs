using Xunit;
using KtD_Lab_2.Data;
using KtD_Lab_2.Models;
using KtD_Lab_2.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KtD_Lab_2.Tests;

public class IntegrationTests
{
    private readonly IUserService _userService;
    private readonly IConversationService _conversationService;
    private readonly IMessageService _messageService;

    public IntegrationTests()
    {
        var services = new ServiceCollection();
        services.AddDbContext<MessengerDbContext>(options =>
            options.UseSqlite("Data Source=test_messenger.db"));
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();

        var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MessengerDbContext>();
            db.Database.EnsureCreated();
        }
            
        _userService = provider.GetRequiredService<IUserService>();
        _conversationService = provider.GetRequiredService<IConversationService>();
        _messageService = provider.GetRequiredService<IMessageService>();
    }

    [Fact]
    public async Task FullMessageFlow_GroupChat()
    {
        var alice = await _userService.CreateUserAsync("Alice");
        var bob = await _userService.CreateUserAsync("Bob");

        var conversation = await _conversationService.CreateConversationAsync("group",
            new List<int> { alice.Id, bob.Id });

        var message = await _messageService.SendMessageAsync(conversation.Id, alice.Id, "Hello group!");

        var messages = await _messageService.GetMessagesAsync(conversation.Id);
        Assert.Single(messages);
        Assert.Equal("Hello group!", messages[0].Text);

        await _messageService.UpdateMessageStatusAsync(message.Id, bob.Id, "Delivered");

        var bobMessages = await _messageService.GetMessagesAsync(conversation.Id, bob.Id);
        Assert.Single(bobMessages);
        var bobStatus = bobMessages[0].Statuses.First(s => s.UserId == bob.Id);
        Assert.Equal("Delivered", bobStatus.Status);
    }
}