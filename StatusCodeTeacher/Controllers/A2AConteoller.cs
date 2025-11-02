using Microsoft.AspNetCore.Mvc;
using StatusCodeTeacher.Models;
using StatusCodeTeacher.Services;
using System.Text.RegularExpressions;

namespace StatusCodeTeacher.Controllers
{
    [Route(".well-known")]
    [ApiController]
    public class WellKnownController : ControllerBase
    {
        [HttpGet("agent.json")]
        public IActionResult GetAgentCard()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var agentCard = new AgentCard
            {
                Name = "HTTP Status Code Teacher",
                Description = "An AI agent that teaches developers HTTP status codes through interactive learning",
                Url = $"{baseUrl}/a2a",
                Version = "1.0.0",
                Capabilities = new A2ACapabilities
                {
                    Streaming = false,
                    PushNotifications = false
                },
                Skills = new List<AgentSkill>
                {
                    new AgentSkill
                    {
                        Id = "explain-status-code",
                        Name = "Explain HTTP Status Code",
                        Description = "Explains any HTTP status code with description, common causes, and visual memes",
                        InputModes = new List<string> { "text" },
                        OutputModes = new List<string> { "text" }
                    }
                }
            };

            return Ok(agentCard);
        }
    }

    [Route("a2a")]
    [ApiController]
    public class A2AController : ControllerBase
    {
        private readonly StatusCodeAIService _aiService;
        private readonly ILogger<A2AController> _logger;

        public A2AController(StatusCodeAIService aiService, ILogger<A2AController> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> HandleA2ARequest([FromBody] A2ARequest request)
        {
            _logger.LogInformation("Received A2A request: {Method}", request.Method);

            if (request.Method == "tasks/send")
            {
                var userMessage = request.Params.Parts.FirstOrDefault()?.Text ?? "";
                _logger.LogInformation("User message: {Message}", userMessage);

                var statusCode = ExtractStatusCode(userMessage);
                string responseText;

                if (statusCode.HasValue)
                {
                    var explanation = await _aiService.GetStatusCodeExplanation(statusCode.Value);
                    responseText = FormatExplanation(explanation);
                }
                else
                {
                    responseText = "Hi! I teach HTTP status codes. Ask me about any code like '404' or 'What is 500?'";
                }

                var response = new A2AResponse
                {
                    Id = request.Id,
                    Result = new A2ATask
                    {
                        TaskId = request.Params.TaskId,
                        State = "completed",
                        Message = new A2AMessage
                        {
                            Role = "agent",
                            Parts = new List<A2APart>
                            {
                                new A2APart
                                {
                                    Text = responseText
                                }
                            },
                            MessageId = Guid.NewGuid().ToString(),
                            TaskId = request.Params.TaskId,
                            Kind = "message"
                        }
                    }
                };

                return Ok(response);
            }

            return BadRequest(new { error = "Unsupported method" });
        }

        private int? ExtractStatusCode(string message)
        {
            var match = Regex.Match(message, @"\b([1-5][0-9]{2})\b");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int code))
            {
                return code;
            }
            return null;
        }

        private string FormatExplanation(StatusCodeInfo info)
        {
            return $@"📚 HTTP {info.Code} - {info.Title}

{info.Description}

**Common Causes:**
{info.CommonCauses}

**Category:** {info.Category}

🎨 Visual: {info.MemeUrl}";
        }
    }
}