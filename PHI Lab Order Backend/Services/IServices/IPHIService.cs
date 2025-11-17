namespace PHI_Lab_Order_Backend.Services.IServices
{
    public interface IPHIService
    {
        Task<string> ProcessFileAsync(IFormFile file, string outputDir);
        string RedactPHI(string content);
        void ValidateFiles(List<IFormFile> files);
    }
}
