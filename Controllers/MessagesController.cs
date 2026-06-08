using Microsoft.AspNetCore.Mvc;
using KtD_Lab_2.Services;

namespace KtD_Lab_2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;

    public MessagesController(IMessageService messageService) => _messageService = messageService;

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        try
        {
            var message = await _messageService.SendMessageAsync(
                request.ConversationId, request.SenderId, request.Text);
            return CreatedAtAction(nameof(GetMessages), new { conversationId = message.ConversationId }, message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("conversation/{conversationId}")]
    public async Task<IActionResult> GetMessages(int conversationId, [FromQuery] int? userId)
    {
        var messages = await _messageService.GetMessagesAsync(conversationId, userId);
        return Ok(messages);
    }

    [HttpPatch("{messageId}/status")]
    public async Task<IActionResult> UpdateMessageStatus(int messageId, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            await _messageService.UpdateMessageStatusAsync(messageId, request.UserId, request.Status);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public class SendMessageRequest
{
    public int ConversationId { get; set; }
    public int SenderId { get; set; }
    public string Text { get; set; } = string.Empty;
}

public class UpdateStatusRequest
{
    public int UserId { get; set; }
    public string Status { get; set; } = "Delivered";
}