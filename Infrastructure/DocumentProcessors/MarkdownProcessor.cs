using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;

namespace SingleFileTranslationAPI.Infrastructure.DocumentProcessors
{
    public class MarkdownProcessor : IDocumentProcessor
    {
        private readonly ITranslationProvider _translator;

        public MarkdownProcessor(ITranslationProvider translator)
        {
            _translator = translator;
        }

        public bool CanProcess(string contentType)
            => contentType.Contains("markdown") || contentType.Contains("text/plain");

        public async Task<string> ExtractAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var markdown = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(markdown))
                throw new Exception("Markdown content is empty.");

            return markdown;
        }

        public Task<byte[]> RebuildAsync(string translatedMarkdown)
        {
            if (string.IsNullOrWhiteSpace(translatedMarkdown))
                translatedMarkdown = string.Empty;

            return Task.FromResult(Encoding.UTF8.GetBytes(translatedMarkdown));
        }

        //public async Task<byte[]> RebuildAsync(string markdown)
        //{
        //    var pipeline = new MarkdownPipelineBuilder().Build();
        //    var document = Markdown.Parse(markdown, pipeline);

        //    await TraverseBlocks(document);

        //    var html = Markdig.Markdown.ToHtml(document.ToString());
        //    return System.Text.Encoding.UTF8.GetBytes(html);
        //}

        //private async Task TraverseBlocks(MarkdownObject node)
        //{
        //    if (node is ParagraphBlock paragraph)
        //    {
        //        await TraverseInline(paragraph.Inline);
        //    }

        //    if (node is ListBlock list)
        //    {
        //        foreach (var item in list)
        //            await TraverseBlocks(item);
        //    }

        //    if (node is ContainerBlock container)
        //    {
        //        foreach (var child in container)
        //            await TraverseBlocks(child);
        //    }
        //}

        //private async Task TraverseInline(ContainerInline inline)
        //{
        //    foreach (var child in inline)
        //    {
        //        if (child is LiteralInline literal)
        //        {
        //            var text = literal.Content.ToString();

        //            if (!string.IsNullOrWhiteSpace(text))
        //            {
        //                var translated = await SafeTranslateAsync(text);
        //                literal.Content = new Markdig.Helpers.StringSlice(translated);
        //            }
        //        }
        //        else if (child is ContainerInline container)
        //        {
        //            await TraverseInline(container);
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
