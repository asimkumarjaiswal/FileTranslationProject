using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class WordProcessor : IDocumentProcessor
    {
        public bool CanProcess(string contentType)
            => contentType.Contains("word");

        public async Task<string> ExtractAsync(Stream stream)
        {
            using var doc = WordprocessingDocument.Open(stream, false);
            var body = doc.MainDocumentPart.Document.Body;
            return await Task.FromResult(body.InnerText);
        }

        public Task<byte[]> RebuildAsync(string translatedText)
        {
            if (string.IsNullOrWhiteSpace(translatedText))
                translatedText = string.Empty;

            // Optional: protect against extremely large content (avoid memory issues)
            if (translatedText.Length > 5_000_000)
                throw new Exception("Document too large to rebuild safely.");

            var ms = new MemoryStream();

            using (var doc = WordprocessingDocument.Create(ms,WordprocessingDocumentType.Document,true)) // ✅ Keep stream open
            {
                var mainPart = doc.AddMainDocumentPart();

                var body = new Body();

                // ✅ Split text into paragraphs (handles Windows/Linux line breaks)
                var paragraphs = translatedText
                    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                foreach (var para in paragraphs)
                {
                    var paragraph = new Paragraph(
                        new Run(
                            new Text(para ?? string.Empty)
                            {
                                Space = SpaceProcessingModeValues.Preserve // ✅ preserves spaces
                            }
                        )
                    );

                    body.Append(paragraph);
                }

                mainPart.Document = new Document(body);
                mainPart.Document.Save();
            }

            // ✅ Reset stream position before reading
            ms.Position = 0;

            return Task.FromResult(ms.ToArray());
        }
    }
}
