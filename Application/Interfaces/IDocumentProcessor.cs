using Azure.AI.DocumentIntelligence;

namespace SingleFileTranslationAPI.Application.Interfaces
{
    public interface IDocumentProcessor
    {
        Task<string> ExtractTextAsync(Stream documentStream);
        Task<AnalyzeResult?> ExtractStructureAsync(Stream documentStream, string contentType);
        Task<Stream> ReconstructDocumentAsync(AnalyzeResult? structure, string translatedText);
    }
}
