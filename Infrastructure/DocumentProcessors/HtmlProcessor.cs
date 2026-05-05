using AngleSharp;
using AngleSharp.Dom;
using Azure.AI.DocumentIntelligence;
using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class HtmlProcessor : IDocumentProcessor
    {
        public async Task<string> ExtractTextAsync(Stream documentStream)
        {
            using var reader = new StreamReader(documentStream, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        public Task<AnalyzeResult?> ExtractStructureAsync(Stream documentStream, string contentType)
        {
            // For HTML, structure can be parsed if needed
            return Task.FromResult<AnalyzeResult?>(null);
        }

        public async Task<Stream> ReconstructDocumentAsync(AnalyzeResult? structure, string translatedText)
        {
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(translatedText));
            ms.Position = 0;
            return ms;
        }
    }
}
