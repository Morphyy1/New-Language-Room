using System.Net.Http.Headers;
using System.Text.Json;
using LanguageWhisper.Domain.Interfaces;

namespace LanguageWhisper.Infrastructure.Services;

public class WhisperStreamingService : IWhisperStreamingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _endpoint;
    private readonly string _model;

    public WhisperStreamingService(HttpClient httpClient, string apiKey,
        string endpoint = "https://api.openai.com/v1/audio/transcriptions",
        string model = "whisper-1")
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _endpoint = endpoint;
        _model = model;
    }

    public async Task<ChunkTranscriptionResult> TranscribeChunkAsync(
        byte[] audioData, string language, string? contextPrompt = null)
    {
        using var formData = new MultipartFormDataContent();
        using var audioContent = new ByteArrayContent(audioData);
        audioContent.Headers.ContentType = new MediaTypeHeaderValue("audio/webm");
        formData.Add(audioContent, "file", "chunk.webm");
        formData.Add(new StringContent(_model), "model");
        formData.Add(new StringContent(language), "language");
        formData.Add(new StringContent("word"), "response_format");
        formData.Add(new StringContent("true"), "timestamp_granularities[]");

        if (!string.IsNullOrEmpty(contextPrompt))
        {
            formData.Add(new StringContent(contextPrompt), "prompt");
        }

        var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = formData
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var whisperResponse = JsonSerializer.Deserialize<WhisperResponse>(json, options);

        return new ChunkTranscriptionResult
        {
            Text = whisperResponse?.Text ?? string.Empty,
            Words = whisperResponse?.Words.Select(w => new WordTiming
            {
                Word = w.Word,
                Start = w.Start,
                End = w.End,
                Confidence = w.Confidence
            }).ToList() ?? [],
            Language = language
        };
    }

    public async Task<WhisperResponse> TranscribeAsync(Stream completeAudio, string language = "en")
    {
        using var formData = new MultipartFormDataContent();
        using var audioContent = new StreamContent(completeAudio);
        audioContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        formData.Add(audioContent, "file", "audio.wav");
        formData.Add(new StringContent(_model), "model");
        formData.Add(new StringContent(language), "language");
        formData.Add(new StringContent("word"), "response_format");
        formData.Add(new StringContent("true"), "timestamp_granularities[]");

        var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = formData
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<WhisperResponse>(json, options) ?? new WhisperResponse();
    }
}
