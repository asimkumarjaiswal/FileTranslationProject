namespace SingleFileTranslationAPI.Application.Interfaces
{
    public interface IDocumentProcessor
    {
        bool CanProcess(string contentType);
        Task<string> ExtractAsync(Stream fileStream);
        Task<byte[]> RebuildAsync(string translatedText);
    }
}
