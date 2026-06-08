using Microsoft.AspNetCore.Mvc;
using KtD_Lab_2.Services;

namespace KtD_Lab_2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversationsController : ControllerBase
{
    private readonly IConversationService _conversationService;

    public ConversationsController(IConversationService conversationService) =>
        _conversationService = conversationService;

    [HttpPost]
    public async Task<IActionResult> CreateConversation([FromBody] CreateConversationRequest request)
    {
        try
        {
            var conversation = await _conversationService.CreateConversationAsync(
                request.Type, request.ParticipantIds);
            return CreatedAtAction(nameof(GetConversation), new { id = conversation.Id }, conversation);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetConversation(int id)
    {
        var conversation = await _conversationService.GetConversationAsync(id);
        return conversation == null ? NotFound() : Ok(conversation);
    }
}

public class CreateConversationRequest
{
    public string Type { get; set; } = "direct";
    public List<int> ParticipantIds { get; set; } = new();
}