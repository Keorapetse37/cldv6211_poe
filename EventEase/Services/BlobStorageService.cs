using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EventEase.Services
{
    // Uploads images to Azurite locally (UseDevelopmentStorage=true) and to a
    // real Azure Storage account in production - only the connection string changes.
    public class BlobStorageService
    {
        private readonly string _connectionString;
        private readonly string _containerName = "venue-images";

        public BlobStorageService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BlobStorage")
                                ?? "UseDevelopmentStorage=true";
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            var container = new BlobContainerClient(_connectionString, _containerName);
            await container.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // unique file name to avoid overwriting
            var blobName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var blob = container.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blob.UploadAsync(stream, new BlobHttpHeaders { ContentType = file.ContentType });

            return blob.Uri.ToString();
        }
    }
}
