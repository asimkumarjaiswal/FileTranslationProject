using AngleSharp;
using AngleSharp.Dom;
using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class HtmlProcessor : IDocumentProcessor
    {
        private readonly ITranslationProvider _translator;

        public HtmlProcessor(ITranslationProvider translator)
        {
            _translator = translator;
        }

        public bool CanProcess(string contentType)
            => contentType.Contains("html");

        public async Task<string> ExtractAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var html = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(html))
                throw new Exception("HTML content is empty.");

            return html;
        }
        public Task<byte[]> RebuildAsync(string translatedHtml)
        {
            if (string.IsNullOrWhiteSpace(translatedHtml))
                translatedHtml = string.Empty;

            return Task.FromResult(Encoding.UTF8.GetBytes(translatedHtml));
        }

        //public async Task<byte[]> RebuildAsync(string htmlContent)
        //{
        //    var config = Configuration.Default;
        //    var context = BrowsingContext.New(config);

        //    var document = await context.OpenAsync(req => req.Content(htmlContent));

        //    await TraverseAndTranslate(document.Body);

        //    var resultHtml = document.DocumentElement.OuterHtml;

        //    return System.Text.Encoding.UTF8.GetBytes(resultHtml);
        //}

        //private async Task TraverseAndTranslate(INode node)
        //{
        //    foreach (var child in node.ChildNodes)
        //    {
        //        if (child.NodeType == NodeType.Text)
        //        {
        //            var textContent = child.TextContent;

        //            if (!string.IsNullOrWhiteSpace(textContent))
        //            {
        //                var translated = await SafeTranslateAsync(textContent);
        //                child.TextContent = translated;
        //            }
        //        }
        //        else
        //        {
        //            await TraverseAndTranslate(child);
        //        }
        //    }
        //}

        //private async Task<string> SafeTranslateAsync(string text)
        //{
        //    const int chunkSize = 4000;

        //    if (text.Length <= chunkSize)
        //        return await _translator.TranslateAsync(text, "en");

        //    var result = new List<string>();

        //    for (int i = 0; i < text.Length; i += chunkSize)
        //    {
        //        var chunk = text.Substring(i, Math.Min(chunkSize, text.Length - i));
        //        var translated = await _translator.TranslateAsync(chunk, "en");
        //        result.Add(translated);
        //    }

        //    return string.Join("", result);
        //}
    }
}
