namespace AzureLearningAPI.Interface
{
    public interface IBlobService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }
}
