using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureLearningAPI.Interface;

namespace AzureLearningAPI.Service
{
    public class BlobService: IBlobService 
    {
        private readonly string _connectionString=string.Empty;
        private readonly string _containerName=string.Empty;

        public BlobService(IConfiguration configuration)
        {
            _connectionString = configuration["AzureBlob:ConnectionString"];
            _containerName = configuration["AzureBlob:ContainerName"];
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            // Validate image (basic check)
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg" };
            if (!allowedTypes.Contains(file.ContentType))
                throw new Exception("Invalid file type");

            // Create container client
            var container = new BlobContainerClient(_connectionString, _containerName);

            // Create container if not exists
            await container.CreateIfNotExistsAsync(PublicAccessType.None);

            // Unique file name
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";

            var blob = container.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blob.UploadAsync(stream, new BlobHttpHeaders
                {
                    ContentType = file.ContentType
                });
            }

            return blob.Uri.ToString();
        }
    }
}
