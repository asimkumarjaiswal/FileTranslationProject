namespace SingleFileTranslationAPI.Application.Interfaces
{
    public interface ITranslationProvider
    {
        Task<string> TranslateAsync(string text, string targetLanguage, string? sourceLanguage = null);
    }
}
