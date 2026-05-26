using System.Collections.Concurrent;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using LanguageWhisper.Domain.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace LanguageWhisper.Hubs;

public class KaraokeHub : Hub
{
    private readonly IWhisperStreamingService _whisperStreaming;
    private readonly ITextAlignmentService _alignmentService;
    private readonly TaskService _taskService;
    private readonly ILogger<KaraokeHub> _logger;

    private static readonly ConcurrentDictionary<string, KaraokeSession> Sessions = new();

    public KaraokeHub(
        IWhisperStreamingService whisperStreaming,
        ITextAlignmentService alignmentService,
        TaskService taskService,
        ILogger<KaraokeHub> logger)
    {
        _whisperStreaming = whisperStreaming;
        _alignmentService = alignmentService;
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
            TaskId = studentTask.TaskId,
            ExpectedText = studentTask.TextToRead,
            Language = "en",
            ConnectionId = Context.ConnectionId,
            StartTime = DateTime.UtcNow
        };

        Sessions[sessionId] = session;

        var words = studentTask.TextToRead
            .Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Where(w => w.Length > 0)
            .ToList();

        await Clients.Caller.SendAsync("SessionStarted", new
        {
            sessionId,
            expectedText = studentTask.TextToRead,
            words
        });

        _logger.LogInformation("Karaoke session started: {SessionId} for studentTask {StudentTaskId}",
            sessionId, studentTaskId);
    }

    public async Task ReceiveAudioChunk(byte[] audioData, long timestamp)
    {
        var sessionId = Context.ConnectionId;

        if (!Sessions.TryGetValue(sessionId, out var session))
        {
            await Clients.Caller.SendAsync("Error", "Сессия не найдена. Начните задание заново.");
            return;
        }

        try
        {
            var result = await _whisperStreaming.TranscribeChunkAsync(
                audioData, session.Language, session.ContextPrompt);

            session.UpdateContext(result.Text);

            var alignment = _alignmentService.AlignChunk(
                session.ExpectedText, result, session.CurrentWordIndex, timestamp);

            session.CurrentWordIndex = alignment.CurrentWordIndex;
            session.Errors.AddRange(alignment.Errors);

            await Clients.Caller.SendAsync("WordUpdate", new
            {
                timestamp,
                recognizedWords = alignment.RecognizedWords.Select(w => new
                {
                    w.Word, w.Start, w.End, w.Confidence
                }),
                currentWordIndex = alignment.CurrentWordIndex,
                currentWord = alignment.CurrentWord,
                errors = alignment.Errors.Select(e => new
                {
                    e.WordPosition, e.ExpectedWord, e.RecognizedWord,
                    e.ErrorMessage, e.IsError
                }),
                confidence = alignment.Confidence,
                progressPercent = alignment.ProgressPercent
            });

            session.LastUpdateTime = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing audio chunk for session {SessionId}", sessionId);
            await Clients.Caller.SendAsync("Error", "Ошибка обработки аудио");
        }
    }

    public async Task EndSession()
    {
        var sessionId = Context.ConnectionId;

        if (!Sessions.TryRemove(sessionId, out var session))
            return;

        try
        {
            var totalWords = TokenizeCount(session.ExpectedText);
            var correctCount = totalWords - session.Errors.Count(e => e.IsError);
            var accuracy = totalWords > 0
                ? Math.Round((decimal)correctCount / totalWords * 100, 2)
                : 0;

            var errorDtos = session.Errors
                .Where(e => e.IsError)
                .Select(e => new WordErrorDto
                {
                    WordPosition = e.WordPosition,
                    ExpectedWord = e.ExpectedWord,
                    RecognizedWord = e.RecognizedWord,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    ErrorMessage = e.ErrorMessage
                }).ToList();

            try
            {
                await _taskService.SubmitAttemptAsync(session.StudentTaskId,
                    string.Join(" ", session.Errors.Select(e => e.RecognizedWord ?? "")),
                    errorDtos);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to save attempt for session {SessionId}", sessionId);
            }

            await Clients.Caller.SendAsync("SessionEnded", new
            {
                accuracy,
                totalWords,
                correctWords = correctCount,
                errors = errorDtos.Select(e => new
                {
                    e.WordPosition, e.ExpectedWord, e.RecognizedWord,
                    e.ErrorMessage
                }),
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

    private static int TokenizeCount(string text)
    {
        return text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Count(w => w.Length > 0);
    }
}

public class KaraokeSession
{
    public string SessionId { get; set; } = string.Empty;
    public int StudentTaskId { get; set; }
    public int TaskId { get; set; }
    public string ExpectedText { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
    public string? ContextPrompt { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime LastUpdateTime { get; set; }
    public string ConnectionId { get; set; } = string.Empty;
    public int CurrentWordIndex { get; set; }
    public List<WordErrorResult> Errors { get; set; } = [];

    public void UpdateContext(string text)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var contextWords = words.Skip(Math.Max(0, words.Length - 50));
        ContextPrompt = string.Join(" ", contextWords);
    }
}
