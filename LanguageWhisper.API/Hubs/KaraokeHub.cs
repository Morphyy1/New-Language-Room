using System.Collections.Concurrent;
using System.Text.Json;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.SignalR;

namespace LanguageWhisper.Hubs;

public class KaraokeHub : Hub
{
    private readonly TaskService _taskService;
    private readonly ILogger<KaraokeHub> _logger;

    private static readonly ConcurrentDictionary<string, KaraokeSession> Sessions = new();

    public KaraokeHub(
        TaskService taskService,
        ILogger<KaraokeHub> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    public async Task StartSession(int studentTaskId)
    {
        var sessionId = Context.ConnectionId;

        var studentTask = await _taskService.GetStudentTaskByIdAsync(studentTaskId);
        if (studentTask == null)
        {
            await Clients.Caller.SendAsync("Error", "Задание не найдено");
            return;
        }

        var session = new KaraokeSession
        {
            SessionId = sessionId,
            StudentTaskId = studentTaskId,
            ConnectionId = Context.ConnectionId,
            StartTime = DateTime.UtcNow
        };

        Sessions[sessionId] = session;

        var words = TokenizeWords(studentTask.TextToRead);

        await Clients.Caller.SendAsync("SessionStarted", new
        {
            sessionId,
            expectedText = studentTask.TextToRead,
            words
        });

        _logger.LogInformation("Karaoke session started: {SessionId} for studentTask {StudentTaskId}",
            sessionId, studentTaskId);
    }

    public async Task EndSession(int correctWords, int totalWords, string errorsJson, string transcribedText)
    {
        var sessionId = Context.ConnectionId;

        if (!Sessions.TryRemove(sessionId, out var session))
        {
            await Clients.Caller.SendAsync("Error", "Сессия не найдена");
            return;
        }

        try
        {
            var errors = string.IsNullOrEmpty(errorsJson)
                ? new List<WordErrorDto>()
                : JsonSerializer.Deserialize<List<WordErrorDto>>(errorsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<WordErrorDto>();

            var accuracy = totalWords > 0
                ? Math.Round((decimal)correctWords / totalWords * 100, 2)
                : 0;

            try
            {
                await _taskService.SubmitAttemptAsync(session.StudentTaskId, transcribedText, errors);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to save attempt for session {SessionId}", sessionId);
            }

            await Clients.Caller.SendAsync("SessionEnded", new
            {
                accuracy,
                totalWords,
                correctWords,
                duration = (DateTime.UtcNow - session.StartTime).TotalSeconds,
                isPassed = accuracy >= 80
            });

            _logger.LogInformation("Karaoke session ended: {SessionId}, accuracy: {Accuracy}%",
                sessionId, accuracy);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ending session {SessionId}", sessionId);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (Sessions.TryRemove(Context.ConnectionId, out var session))
        {
            _logger.LogWarning("Client disconnected unexpectedly: {SessionId}", Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    private static List<string> TokenizeWords(string text)
    {
        return text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Where(w => w.Length > 0)
            .ToList();
    }
}

public class KaraokeSession
{
    public string SessionId { get; set; } = string.Empty;
    public int StudentTaskId { get; set; }
    public DateTime StartTime { get; set; }
    public string ConnectionId { get; set; } = string.Empty;
}
