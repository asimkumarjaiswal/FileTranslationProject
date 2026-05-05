using Azure.AI.DocumentIntelligence;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class WordProcessor : IDocumentProcessor
    {
        public async Task<string> ExtractTextAsync(Stream documentStream)
        {
            using var doc = WordprocessingDocument.Open(documentStream, false);
            var mainPart = doc.MainDocumentPart;
            if (mainPart == null || mainPart.Document == null || mainPart.Document.Body == null)
            {
                return string.Empty;
            }
            var body = mainPart.Document.Body;
            return await Task.FromResult(body.InnerText);
        }

        public Task<AnalyzeResult?> ExtractStructureAsync(Stream documentStream, string contentType)
        {
            // For Word, structure can be parsed with OpenXML if needed
            return Task.FromResult<AnalyzeResult?>(null);
        }

        public async Task<Stream> ReconstructDocumentAsync(AnalyzeResult? structure, string translatedText)
        {
            var ms = new MemoryStream();
            using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document, true))
            {
                var mainPart = doc.AddMainDocumentPart();
                var body = new Body();

                var paragraphs = translatedText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                foreach (var para in paragraphs)
                {
                    var paragraph = new Paragraph(new Run(new Text(para ?? string.Empty)
                    {
                        Space = SpaceProcessingModeValues.Preserve
                    }));
                    body.Append(paragraph);
                }

                mainPart.Document = new Document(body);
                mainPart.Document.Save();
            }
            ms.Position = 0;
            return ms;
        }
    }
}
