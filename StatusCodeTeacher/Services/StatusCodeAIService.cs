using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using StatusCodeTeacher.Models;
using System.Text.Json;

namespace StatusCodeTeacher.Services
{
    public class StatusCodeAIService
    {
        private readonly AnthropicClient _client;

        public StatusCodeAIService(string apiKey)
        {
            _client = new AnthropicClient(apiKey);
        }

        public async Task<StatusCodeInfo> GetStatusCodeExplanation(int code)
        {
            var prompt = $@"Explain HTTP status code {code} in this exact JSON format:
{{
    ""title"": ""Short title here"",
    ""description"": ""One clear sentence explaining what this code means"",
    ""commonCauses"": ""Three common causes separated by commas"",
    ""category"": ""Client Error or Server Error or Success etc""
}}

Only return the JSON, nothing else.";

            var messages = new List<Message>
            {
                new Message(RoleType.User, prompt)
            };

            var parameters = new MessageParameters
            {
                Messages = messages,
                Model = "claude-sonnet-4-20250514",
                MaxTokens = 300,
                Stream = false
            };

            var response = await _client.Messages.GetClaudeMessageAsync(parameters);
            var content = (response.Content.First() as TextContent)?.Text ?? string.Empty;

            return ParseJsonResponse(code, content);
        }

        private StatusCodeInfo ParseJsonResponse(int code, string jsonResponse)
        {
            try
            {
                var data = JsonSerializer.Deserialize<JsonElement>(jsonResponse);

                return new StatusCodeInfo
                {
                    Code = code,
                    Title = data.GetProperty("title").GetString(),
                    Description = data.GetProperty("description").GetString(),
                    CommonCauses = data.GetProperty("commonCauses").GetString(),
                    Category = data.GetProperty("category").GetString(),
                    MemeUrl = $"https://http.cat/{code}"
                };
            }
            catch
            {
                return new StatusCodeInfo
                {
                    Code = code,
                    Title = "Error",
                    Description = jsonResponse,
                    CommonCauses = "Failed to parse",
                    Category = "Unknown",
                    MemeUrl = $"https://http.cat/{code}"
                };
            }
        }
    }
}