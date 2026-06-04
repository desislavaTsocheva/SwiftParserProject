using Microsoft.AspNetCore.Mvc;
using Serilog;
using SwiftParserApp.Data;
using SwiftParserApp.Services;

namespace SwiftParserApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SwiftController : Controller
    {
        private readonly ISwiftParser _parser;
        public SwiftController(ISwiftParser parser)
        {
            _parser = parser;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadSwiftFile(IFormFile file)
        { 
            if (file == null || file.Length == 0)
            {
                Log.Warning("Опит за качване на празен или несъществуващ файл.");
                return BadRequest("Празен или липсващ файл");
            }

            try
            {
                Log.Information("Обработка на файл: {FileName}", file.FileName);

                using var reader = new StreamReader(file.OpenReadStream());
                string rawText = await reader.ReadToEndAsync();

                var transaction = _parser.ParseMT103(rawText);

                DatabaseContext.SaveTransaction(transaction);

                Log.Information($"Успешно обработено и записано Swift съобщение: {transaction.Reference}");

                return Ok(new { Message = "Файлът е обработен успешно и е записан в базата данни.", Data = transaction });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Грешка при обработката на Swift файла.");
                return StatusCode(500, $"Грешка на сървъра: {ex.Message}");
            }
        }
    }
}
