using Azure.AI.DocumentIntelligence;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using SingleFileTranslationAPI.Application.Interfaces;
using SingleFileTranslationAPI.Application.Services;
using System.Text;
//using UglyToad.PdfPig;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class PdfProcessor : IDocumentProcessor
    {
        private readonly DocumentIntelligenceService _docService;

        public PdfProcessor(DocumentIntelligenceService docService)
        {
            _docService = docService;
        }

        public async Task<string> ExtractTextAsync(Stream documentStream)
        {
            var result = await _docService.AnalyzeDocumentAsync(documentStream, "application/pdf");
            return string.Join("\n", result.Content);
        }

        public async Task<AnalyzeResult?> ExtractStructureAsync(Stream documentStream, string contentType)
        {
            return await _docService.AnalyzeDocumentAsync(documentStream, contentType);
        }

        public async Task<Stream> ReconstructDocumentAsync(AnalyzeResult? structure, string translatedText)
        {
            // Basic PDF generation with translated text, preserving paragraphs.
            var ms = new MemoryStream();
            using (var writer = new PdfWriter(ms))
            using (var pdf = new PdfDocument(writer))
            using (var doc = new Document(pdf))
            {
                var paragraphs = translatedText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                foreach (var para in paragraphs)
                {
                    doc.Add(new Paragraph(para));
                }
            }
            ms.Position = 0;
            return ms;
        }
    }
}
