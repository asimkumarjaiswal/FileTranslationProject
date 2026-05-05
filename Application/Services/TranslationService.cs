using Azure;
using Azure.AI.Translation.Document;
using Newtonsoft.Json.Linq;
using SingleFileTranslationAPI.Application.Interfaces;
using System.Text;

namespace SingleFileTranslationAPI.Application.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly IEnumerable<IDocumentProcessor> _processors;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public TranslationService(
            IEnumerable<IDocumentProcessor> processors,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _processors = processors;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<byte[]> TranslateAsync(IFormFile file, string targetLang, string? sourceLang)
        {
            if (file.Length == 0)
                throw new Exception("Empty file");

            var processor = GetProcessor(file.FileName);
            if (processor == null)
                throw new Exception("Unsupported file type");

            using var stream = file.OpenReadStream();
            var text = await processor.ExtractTextAsync(stream);

            var translatedText = await TranslateTextAsync(text, targetLang, sourceLang);

            stream.Position = 0;
            var structure = await processor.ExtractStructureAsync(stream, file.ContentType);
            var resultStream = await processor.ReconstructDocumentAsync(structure, translatedText);

            using var ms = new MemoryStream();
            await resultStream.CopyToAsync(ms);
            return ms.ToArray();
        }

        public async Task<string> TranslateTextAsync(string text, string toLanguage, string? fromLanguage = null)
        {
            var endpoint = _configuration["Azure:Translator:Endpoint"];
            var apiKey = _configuration["Azure:Translator:ApiKey"];
            var region = _configuration["Azure:Translator:Region"];

            var route = $"/translate?api-version=3.0&to={toLanguage}";
            if (!string.IsNullOrEmpty(fromLanguage))
                route += $"&from={fromLanguage}";

            var requestBody = new object[] { new { Text = text } };
            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiKey);
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", region);

            var response = await client.PostAsync(endpoint.TrimEnd('/') + route, content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            var json = JArray.Parse(responseBody);
            return json[0]["translations"][0]["text"]?.ToString() ?? string.Empty;
        }

        private IDocumentProcessor? GetProcessor(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("PdfProcessor")),
                ".txt" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("TextProcessor")),
                ".html" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("HtmlProcessor")),
                ".htm" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("HtmlProcessor")),
                ".md" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("MarkdownProcessor")),
                ".docx" => _processors.FirstOrDefault(p => p.GetType().Name.Contains("WordProcessor")),
                _ => null
            };
        }
    }
}
