using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SingleFileTranslationAPI.Application.Interfaces
{
    public interface ITranslationService
    {
        Task<byte[]> TranslateAsync(IFormFile file, string targetLanguage, string? sourceLanguage);
    }
}
