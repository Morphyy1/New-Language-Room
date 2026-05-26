namespace LanguageWhisper.Domain.Interfaces;

public interface IWhisperStreamingService
{
    Task<ChunkTranscriptionResult> TranscribeChunkAsync(byte[] audioData, string language, string? contextPrompt = null);
    Task<WhisperResponse> TranscribeAsync(Stream completeAudio, string language = "en");
}
