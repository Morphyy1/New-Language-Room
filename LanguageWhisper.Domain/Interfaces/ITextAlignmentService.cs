namespace LanguageWhisper.Domain.Interfaces;

public interface ITextAlignmentService
{
    ChunkAlignmentResult AlignChunk(string expectedText, ChunkTranscriptionResult chunk, int currentWordIndex, long timestamp);
    AnalysisResult AlignComplete(string expectedText, WhisperResponse transcription);
}
