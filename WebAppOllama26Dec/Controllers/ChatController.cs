using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using WebAppOllama26Dec.Models;
using WebAppOllama26Dec.Services;

namespace WebAppOllama26Dec.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly IChatClient _chatClient;

        public ChatController(ChatService chatService, IChatClient chatClient)
        {
            _chatService = chatService;
            _chatClient = chatClient;
        }

        [HttpPost("global")]
        public async Task<ActionResult<ChatResponse>> Global([FromBody] ChatRequestModel request)
        {
            _chatService.AddUserMessage(request.Question);
            var messages = new List<ChatMessage> {
                new(ChatRole.System, "You are a helpful AI Assistant") };
            messages.AddRange(_chatService.GetHistory());
            try
            {

                var completion = await _chatClient.GetResponseAsync(messages, new ChatOptions { MaxOutputTokens = 256 }); // { MaxOutputTokens = 1024 }
                string answer = completion.Text;
                _chatService.AddAssistantMessage(answer);
                return Ok(answer);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, ex.Message);
            }
        }
    }
}
