using PHI_Lab_Order_Backend.Services.IServices;
using System.Text.RegularExpressions;

namespace PHI_Lab_Order_Backend.Services
{
    public class PHIService : IPHIService
    {
        private readonly ILogService _log;
        private readonly string[] allowedExtensions = new[] { ".txt" };
        private const long maxFileSizeBytes = 5 * 1024 * 1024; // 5MB Limit

        public PHIService(ILogService log)
        {
            _log = log;
        }
        /// <summary>
        /// Process a single uploaded file, redact PHI, and save it.
        /// </summary>
        public async Task<string> ProcessFileAsync(IFormFile file, string outputDir)
        {
            try
            {
                _log.Log($"Starting processing for file: {file.FileName}");

                if (!Directory.Exists(outputDir))
                    Directory.CreateDirectory(outputDir);

                string content;
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    content = await reader.ReadToEndAsync();
                }

                _log.Log($"File read successfully: {file.FileName}");

                string sanitizedContent = RedactPHI(content);

                string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                string extension = Path.GetExtension(file.FileName);
                string sanitizedFileName = $"{fileName}_sanitized{extension}";

                string outputPath = Path.Combine(outputDir, sanitizedFileName);

                await File.WriteAllTextAsync(outputPath, sanitizedContent);

                _log.Log($"Sanitized file saved: {outputPath}");

                return outputPath;
            }
            catch (Exception ex)
            {
                _log.LogError($"Failed processing file: {file.FileName}", ex);
                throw;
            }
        }

        /// <summary>
        /// Redacts PHI using regular expressions
        /// </summary>
        public string RedactPHI(string content)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            // Patterns for PHI
            var patterns = new Dictionary<string, string>
            {
                // Patient Name: John Doe
                { @"(Patient Name:\s*)(.+)", "$1[REDACTED]" },

                // Date of Birth: 01/23/1980
                { @"(Date of Birth:\s*)(\d{2}\/\d{2}\/\d{4})", "$1[REDACTED]" },

                // SSN: 123-45-6789
                { @"(\d{3}-\d{2}-\d{4})", "[REDACTED]" },

                // Address
                { @"(Address:\s*)(.+)", "$1[REDACTED]" },

                // Phone Number: (555) 123-4567 or 555-555-5555
                { @"(\(?\d{3}\)?[-\s]?\d{3}-\d{4})", "[REDACTED]" },

                // Email
                { @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}", "[REDACTED]" },

                // Medical Record Number
                { @"(Medical Record Number:\s*)(.+)", "$1[REDACTED]" }
            };

            // Apply redactions
            foreach (var p in patterns)
            {
                content = Regex.Replace(content, p.Key, p.Value, RegexOptions.IgnoreCase);
            }

            return content;
        }

        public void ValidateFiles(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                throw new Exception("No files uploaded.");

            foreach (var file in files)
            {
                var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

                // Validate extension
                if (!allowedExtensions.Contains(ext))
                {
                    _log.LogError($"Invalid file type: {file.FileName}", new Exception("Invalid file type"));
                    throw new Exception($"Invalid file type for {file.FileName}. Only .txt files are allowed.");
                }

                // Validate file size (optional)
                if (file.Length == 0)
                {
                    _log.LogError($"Empty file detected: {file.FileName}", new Exception("Empty file"));
                    throw new Exception($"{file.FileName} is empty.");
                }

                if (file.Length > maxFileSizeBytes)
                {
                    _log.LogError($"File too large: {file.FileName}", new Exception("File too large"));
                    throw new Exception($"{file.FileName} exceeds the maximum size limit of 5MB.");
                }
            }

            _log.Log("File validation successful.");
        }
    }
}
