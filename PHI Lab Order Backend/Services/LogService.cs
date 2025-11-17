using PHI_Lab_Order_Backend.Services.IServices;

namespace PHI_Lab_Order_Backend.Services
{
    public class LogService : ILogService
    {
        private readonly string _logDirectory;
        private readonly string _logFilePath;

        public LogService(IWebHostEnvironment env)
        {
            _logDirectory = Path.Combine(env.ContentRootPath, "Logs");

            if (!Directory.Exists(_logDirectory))
                Directory.CreateDirectory(_logDirectory);

            _logFilePath = Path.Combine(_logDirectory, $"Log_{DateTime.UtcNow:yyyyMMdd}.txt");
        }

        public void Log(string message)
        {
            File.AppendAllText(_logFilePath,
                $"{DateTime.UtcNow:u} [INFO] {message}{Environment.NewLine}");
        }

        public void LogError(string message, Exception ex)
        {
            File.AppendAllText(_logFilePath,
                $"{DateTime.UtcNow:u} [ERROR] {message} | Exception: {ex.Message}{Environment.NewLine}");
        }
    }
}
