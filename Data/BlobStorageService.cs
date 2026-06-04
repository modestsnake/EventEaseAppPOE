using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EventEaseApp.Data
{
    /// <summary>
    /// Service to handle file uploads to Azure Blob Storage.
    /// Part 3 Fix: Replaced local disk storage with actual Azure Blob Storage (Azurite for local dev).
    /// </summary>
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName = "venue-images";

        public BlobStorageService(IConfiguration configuration)
        {
            // Retrieve connection string from appsettings.json
            string connectionString = configuration.GetConnectionString("AzureStorage") 
                ?? "UseDevelopmentStorage=true";
            
            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        /// <summary>
        /// Uploads a file to Azure Blob Storage and returns the public URL.
        /// </summary>
        /// <param name="fileStream">The stream of the file to upload.</param>
        /// <param name="fileName">The original name of the file.</param>
        /// <returns>The URL of the uploaded blob.</returns>
        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            
            // Ensure container exists and is public for image viewing
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
            var blobClient = containerClient.GetBlobClient(uniqueFileName);

            await blobClient.UploadAsync(fileStream, true);

            // Return the absolute URI of the blob
            return blobClient.Uri.ToString();
        }
    }
}
