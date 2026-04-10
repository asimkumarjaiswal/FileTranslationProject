using Azure;
using Azure.AI.Translation.Text;
using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Infrastructure.Azure
{
    public class AzureTranslatorProvider : ITranslationProvider
    {
        private readonly TextTranslationClient _client;

        public AzureTranslatorProvider(IConfiguration config)
        {
            var endpoint = config["AzureTranslator:Endpoint"];
            var key = config["AzureTranslator:Key"];
            AzureKeyCredential credential = new AzureKeyCredential(key);

            _client = new TextTranslationClient(credential, new Uri(endpoint));
        }

        public async Task<string> TranslateAsync(string text, string targetLanguage, string? sourceLanguage = null)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var response = await _client.TranslateAsync(targetLanguage,text,sourceLanguage);

            return response.Value.First().Translations.First().Text;
        }
    }
}
