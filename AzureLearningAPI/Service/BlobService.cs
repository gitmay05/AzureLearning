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

        // Downloads an image from the configured Azure Blob Storage container.
        public async Task<(byte[] Content, string ContentType)> GetImageAsync(string fileName)
        {
            // Stop the request when no blob name was provided.
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name is required.", nameof(fileName));

            // Create a client for the configured blob container.
            var container = new BlobContainerClient(_connectionString, _containerName);

            // Get a client that points to the requested image blob.
            var blob = container.GetBlobClient(fileName);

            // Download the blob content and its metadata from Azure Storage.
            var download = await blob.DownloadContentAsync();

            // Read the downloaded image bytes into memory for the API response.
            var content = download.Value.Content.ToArray();

            // Use the stored content type, or return a safe image default when it is unavailable.
            var contentType = download.Value.Details.ContentType;

            // Return both the image bytes and the MIME type needed by the caller.
            return (content, string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);
        }
    }
}
