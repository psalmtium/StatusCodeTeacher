using Quartz;
using StatusCodeTeacher.Models;
using StatusCodeTeacher.Services;

namespace StatusCodeTeacher.Jobs
{
    public class DailyStatusCodeJob : IJob
    {
        private readonly StatusCodeAIService _aiService;
        private readonly DiscordService _discordService;
        private readonly ILogger<DailyStatusCodeJob> _logger;

        private static readonly int[] StatusCodes = new[]
{ 
        // Success
        200, 201, 202, 204,
    
        // Redirection
        301, 302, 304, 307, 308,
    
        // Client Errors
        400, 401, 402, 403, 404, 405, 406, 408, 409, 410, 413, 414, 415, 422, 429,
    
        // Server Errors
        500, 501, 502, 503, 504, 505
};

        public DailyStatusCodeJob(
            StatusCodeAIService aiService,
            DiscordService discordService,
            ILogger<DailyStatusCodeJob> logger)
        {
            _aiService = aiService;
            _discordService = discordService;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Daily Status Code Job started at {time}", DateTime.UtcNow);

            try
            {
                var code = GetRandomStatusCode();
                var explanation = await _aiService.GetStatusCodeExplanation(code);
                var message = FormatDiscordMessage(code, explanation);

                await _discordService.SendMessage(message);

                _logger.LogInformation("Successfully posted status code {code} to Discord", code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing daily status code job");
            }

            _logger.LogInformation("Daily Status Code Job completed");
        }

        private int GetRandomStatusCode()
        {
            var random = new Random();
            return StatusCodes[random.Next(StatusCodes.Length)];
        }

        private string FormatDiscordMessage(int code, StatusCodeInfo explanation)
        {
            return $@"📚 **Status Code of the Day: {code}**

**{explanation.Title}**

{explanation.Description}

**Common Causes:**
{explanation.CommonCauses}

**Category:** {explanation.Category}

🎨 Visual: {explanation.MemeUrl}";
        }
    }
}