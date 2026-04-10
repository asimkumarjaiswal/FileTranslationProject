using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Application.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly IEnumerable<IDocumentProcessor> _processors;
        private readonly ITranslationProvider _translator;

        private const int ChunkSize = 4000;

        public TranslationService(IEnumerable<IDocumentProcessor> processors,
                                  ITranslationProvider translator)
        {
            _processors = processors;
            _translator = translator;
        }

        public async Task<byte[]> TranslateAsync(IFormFile file, string targetLang, string? sourceLang)
        {
            if (file.Length == 0)
                throw new Exception("Empty file");

            if (file.Length > 50 * 1024 * 1024)
                throw new Exception("File exceeds 50MB");

            var processor = _processors.FirstOrDefault(p => p.CanProcess(file.ContentType));

            if (processor == null)
                throw new Exception("Unsupported file type");

            using var stream = file.OpenReadStream();

            var text = await processor.ExtractAsync(stream);

            var chunks = SplitText(text, ChunkSize);

            var translatedChunks = new List<string>();

            foreach (var chunk in chunks)
            {
                var translated = await _translator.TranslateAsync(chunk, targetLang, sourceLang);
                translatedChunks.Add(translated);
            }

            var finalText = string.Join(" ", translatedChunks);

            return await processor.RebuildAsync(finalText);
        }

        private List<string> SplitText(string text, int size)
        {
            var result = new List<string>();

            for (int i = 0; i < text.Length; i += size)
            {
                result.Add(text.Substring(i, Math.Min(size, text.Length - i)));
            }

            return result;
        }
    }
}
