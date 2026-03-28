using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace MCPWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentController : ControllerBase
    {
        private readonly IChatClient _chatClient;
        private readonly List<AITool> _mcpTools;

        // The AddMcpServer().WithToolsFromAssembly() registers 
        // the tools into the DI container as AITool instances.
        public AgentController(IChatClient chatClient, IEnumerable<AITool> mcpTools)
        {
            _chatClient = chatClient;
            _mcpTools = mcpTools.ToList();
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            if (string.IsNullOrEmpty(request.Prompt))
                return BadRequest("Prompt cannot be empty.");

            try
            {
                var messages = new List<ChatMessage>
                {
                    // This forces the LLM to actually read and report your Controller's return values
                    new ChatMessage(ChatRole.System, "You are a booking assistant. When a tool returns a TicketId and SeatNo, you MUST include those specific details in your final confirmation to the user."),
                    new ChatMessage(ChatRole.User, request.Prompt)
                };

                var options = new ChatOptions
                {
                    Tools = _mcpTools,
                    ToolMode = ChatToolMode.Auto,
                    
                };

                // 1. Get the response from the LLM
                var response = await _chatClient.GetResponseAsync(messages, options);

                // 2. In v1.0+, ChatResponse has a direct .Text property 
                // that aggregates the text from the response messages.
                string answer = response.Text ?? "No response text was provided.";

                // 3. To find tool calls, check the 'Messages' property
                // The last message usually contains the final answer, 
                // but tool calls may exist in the preceding messages of the response.
                var toolCalls = response.Messages
                    .SelectMany(m => m.Contents)
                    .OfType<FunctionCallContent>()
                    .Select(f => f.Name)
                    .ToList();

                return Ok(new
                {
                    Answer = answer,
                    ToolsUsed = toolCalls,
                    Model = response.ModelId // Useful for debugging Groq
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Agent Error: {ex.Message}");
            }
        }
    }

    public record ChatRequest(string Prompt);
}