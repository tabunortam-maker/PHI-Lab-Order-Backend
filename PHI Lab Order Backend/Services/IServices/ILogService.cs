namespace PHI_Lab_Order_Backend.Services.IServices
{
    public interface ILogService
    {
        void Log(string message);
        void LogError(string message, Exception ex);
    }
}
