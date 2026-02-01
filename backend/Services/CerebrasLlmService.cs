using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;

namespace backend.Services;

public class CerebrasLlmService : ILlmService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public CerebrasLlmService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GenerateResponseAsync(string systemPrompt, string userPrompt)
    {
        var apiKey = _configuration["AI:CerebrasApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            // Fallback to Mock if key is missing (Safe Default for Demo)
            return await new MockLlmService().GenerateResponseAsync(systemPrompt, userPrompt);
        }

        var requestBody = new
        {
            model = "llama3.1-8b", // Efficient and reliable model
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.7,
            max_tokens = 500
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

        var response = await _httpClient.PostAsync("https://api.cerebras.ai/v1/chat/completions", content); // Fixed URL
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Cerebras API Error ({response.StatusCode}): {errorBody}");
        }

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        var message = document.RootElement
                             .GetProperty("choices")[0]
                             .GetProperty("message")
                             .GetProperty("content")
                             .GetString();

        return message ?? "{}";
    }
}
