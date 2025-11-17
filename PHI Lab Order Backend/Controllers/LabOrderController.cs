using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PHI_Lab_Order_Backend.Services.IServices;

namespace PHI_Lab_Order_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabOrderController : ControllerBase
    {
        private readonly IPHIService _phiService;
        private readonly IWebHostEnvironment _env;
        private readonly ILogService _log;

        public LabOrderController(IPHIService phiService, IWebHostEnvironment env, ILogService log)
        {
            _phiService = phiService;
            _env = env;
            _log = log;
        }

        /// <summary>
        /// Upload and process lab order files
        /// </summary>
        [HttpPost("process")]
        public async Task<IActionResult> ProcessFiles([FromForm] List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded.");

            _log.Log($"{files.Count} files received for processing.");
            try
            {
                // Validate files FIRST
                _phiService.ValidateFiles(files);
            }
            catch (Exception ex)
            {
                _log.LogError("File validation failed.", ex);
                return BadRequest(ex.Message);
            }

            // Initialize directory if not already created
            var outputDir = Path.Combine(_env.ContentRootPath, "SanitizedOutput");
            var processedFiles = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    string outputPath = await _phiService.ProcessFileAsync(file, outputDir);
                    processedFiles.Add(outputPath);
                }
                catch (Exception ex)
                {
                    _log.LogError($"Error processing file in controller: {file.FileName}", ex);
                    return StatusCode(500, $"Error processing {file.FileName}: {ex.Message}");
                }
            }

            _log.Log("All files processed successfully.");

            return Ok(new
            {
                message = "Files processed successfully.",
                files = processedFiles
            });
        }
        [HttpGet("download")]
        public IActionResult DownloadSanitizedFile([FromQuery] string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
                return BadRequest("Filename is required.");

            var outputDir = Path.Combine(_env.ContentRootPath, "SanitizedOutput");
            var filePath = Path.Combine(outputDir, filename);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var contentType = "text/plain";

            return File(fileBytes, contentType, filename);
        }
    }
}
