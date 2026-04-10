using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class TextProcessor : IDocumentProcessor
    {
        public bool CanProcess(string contentType)
            => contentType.Contains("text/plain");

        public async Task<string> ExtractAsync(Stream fileStream)
        {
            using var reader = new StreamReader(fileStream);
            return await reader.ReadToEndAsync();
        }

        public Task<byte[]> RebuildAsync(string translatedText)
        {
            return Task.FromResult(System.Text.Encoding.UTF8.GetBytes(translatedText));
        }
    }
}
