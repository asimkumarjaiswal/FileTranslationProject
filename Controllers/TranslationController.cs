using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SingleFileTranslationAPI.Application.Interfaces;

namespace SingleFileTranslationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService _service;

        public TranslationController(ITranslationService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("translate")]
        public async Task<IActionResult> Translate(IFormFile file, [FromQuery] string targetLanguage,[FromQuery] string? sourceLanguage)
        {
            var result = await _service.TranslateAsync(file, targetLanguage, sourceLanguage);

            return File(result, file.ContentType, $"translated_{file.FileName}");
        }
    }
}
