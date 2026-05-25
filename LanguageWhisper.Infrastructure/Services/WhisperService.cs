using System.Net.Http.Headers;
using System.Text.Json;
using LanguageWhisper.Domain.Interfaces;

namespace LanguageWhisper.Infrastructure.Services;

public class WhisperService : IWhisperService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public WhisperService(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
    }

    public async Task<WhisperResponse> TranscribeAsync(Stream audioStream, string language = "en")
    {
        using var formData = new MultipartFormDataContent();
        using var audioContent = new StreamContent(audioStream);

        audioContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        formData.Add(audioContent, "file", "audio.wav");
        formData.Add(new StringContent("whisper-1"), "model");
        formData.Add(new StringContent(language), "language");
        formData.Add(new StringContent("word"), "response_format");
        formData.Add(new StringContent("true"), "timestamp_granularities[]");

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/audio/transcriptions")
        {
            Content = formData
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var whisperResponse = JsonSerializer.Deserialize<WhisperResponse>(json, options);

        return whisperResponse ?? new WhisperResponse();
    }
}
