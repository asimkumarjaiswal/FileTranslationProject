using Azure;
using Azure.AI.DocumentIntelligence;

namespace SingleFileTranslationAPI.Application.Services
{
    public class DocumentIntelligenceService
    {
        private readonly DocumentIntelligenceClient _client;

        public DocumentIntelligenceService(IConfiguration configuration)
        {
            var endpoint = configuration["Azure:DocumentIntelligence:Endpoint"];
            var apiKey = configuration["Azure:DocumentIntelligence:ApiKey"];
            var credential = new AzureKeyCredential(apiKey);
            _client = new DocumentIntelligenceClient(new Uri(endpoint), credential);
        }

        public async Task<AnalyzeResult> AnalyzeDocumentAsync(Stream documentStream, string contentType)
        {
            // Read the stream into a byte array and wrap it in BinaryData
            using var memoryStream = new MemoryStream();
            await documentStream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            var binaryData = BinaryData.FromBytes(memoryStream.ToArray());

            var operation = await _client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-layout", binaryData);
            return operation.Value;
        }
    }
}
