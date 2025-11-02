using System.Text;
using System.Text.Json;

namespace StatusCodeTeacher.Services
{
    public class DiscordService
    {
        private readonly string _webhookUrl;
        private readonly HttpClient _httpClient;

        public DiscordService(string webhookUrl)
        {
            _webhookUrl = webhookUrl;
            _httpClient = new HttpClient();
        }

        public async Task SendMessage(string message)
        {
            var payload = new
            {
                content = message,
                username = "HTTP Status Teacher"
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_webhookUrl, content);
            response.EnsureSuccessStatusCode();
        }
    }
}