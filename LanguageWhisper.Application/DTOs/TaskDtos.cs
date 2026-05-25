namespace LanguageWhisper.Application.DTOs;

public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TextToRead { get; set; } = string.Empty;
}

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TextToRead { get; set; } = string.Empty;
    public string? ReferenceAudioUrl { get; set; }
    public int TotalWords { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StudentTaskDto
{
    public int StudentTaskId { get; set; }
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TextToRead { get; set; } = string.Empty;
    public string? ReferenceAudioUrl { get; set; }
    public string Status { get; set; } = "Assigned";
    public int CompletedWords { get; set; }
    public int TotalWords { get; set; }
    public decimal? OverallScore { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int AttemptCount { get; set; }
}

public class AssignTaskDto
{
    public int TaskId { get; set; }
    public List<int>? StudentIds { get; set; }
    public DateTime? DueDate { get; set; }
}

public class SubmissionResultDto
{
    public int AttemptId { get; set; }
    public decimal Accuracy { get; set; }
    public bool IsPassed { get; set; }
    public List<WordErrorDto> Errors { get; set; } = [];
    public int TotalWords { get; set; }
    public int CorrectWords { get; set; }
}

public class WordErrorDto
{
    public int WordPosition { get; set; }
    public string ExpectedWord { get; set; } = string.Empty;
    public string? RecognizedWord { get; set; }
    public double StartTime { get; set; }
    public double EndTime { get; set; }
    public string? ErrorMessage { get; set; }
}

public class TaskAttemptDto
{
    public int AttemptNumber { get; set; }
    public decimal? Accuracy { get; set; }
    public DateTime AttemptedAt { get; set; }
    public List<WordErrorDto> Errors { get; set; } = [];
}

public class StudentTaskDetailDto
{
    public int StudentTaskId { get; set; }
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TextToRead { get; set; } = string.Empty;
    public string? ReferenceAudioUrl { get; set; }
    public string Status { get; set; } = "Assigned";
    public decimal? OverallScore { get; set; }
    public int TotalWords { get; set; }
    public int CompletedWords { get; set; }
    public string? StudentAudioUrl { get; set; }
    public string? TranscribedText { get; set; }
    public List<WordErrorDto>? Errors { get; set; }
    public int AttemptCount { get; set; }
}
