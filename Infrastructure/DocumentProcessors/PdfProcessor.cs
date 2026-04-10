using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;
using UglyToad.PdfPig;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class PdfProcessor : IDocumentProcessor
    {
        public bool CanProcess(string contentType)
            => contentType.Contains("pdf");

        public async Task<string> ExtractAsync(Stream fileStream)
        {
            using var document = PdfDocument.Open(fileStream);
            var text = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                text.AppendLine(page.Text);
            }

            return await Task.FromResult(text.ToString());
        }

        public Task<byte[]> RebuildAsync(string translatedText)
        {
            // NOTE: Basic rebuild (text-only PDF)
            return Task.FromResult(System.Text.Encoding.UTF8.GetBytes(translatedText));
        }
    }
}
