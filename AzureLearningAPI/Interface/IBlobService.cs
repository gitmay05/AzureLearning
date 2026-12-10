namespace AzureLearningAPI.Interface
{
    public interface IBlobService
    {
        Task<string> UploadImageAsync(IFormFile file);

        Task<(byte[] Content, string ContentType)> GetImageAsync(string fileName);
    }
}
