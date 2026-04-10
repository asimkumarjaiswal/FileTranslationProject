using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;
//using UglyToad.PdfPig;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class PdfProcessor : IDocumentProcessor
    {
        public bool CanProcess(string contentType)
            => contentType.Contains("pdf");

        public async Task<string> ExtractAsync(Stream fileStream)
        {
            using var document = UglyToad.PdfPig.PdfDocument.Open(fileStream);
            var text = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                text.AppendLine(page.Text);
            }

            return await Task.FromResult(text.ToString());
        }

        public Task<byte[]> RebuildAsync(string translatedText)
        {
            if (string.IsNullOrWhiteSpace(translatedText))
                translatedText = string.Empty;

            using var ms = new MemoryStream();

            using (var writer = new PdfWriter(ms))
            using (var pdf = new iText.Kernel.Pdf.PdfDocument(writer))
            using (var document = new Document(pdf))
            {
                var paragraphs = translatedText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                foreach (var para in paragraphs)
                {
                    document.Add(new Paragraph(para));
                }
            }

            return Task.FromResult(ms.ToArray());
        }
    }
}
