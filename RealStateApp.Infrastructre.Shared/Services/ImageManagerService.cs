using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Domain.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Infrastructre.Shared.Services
{
    public class ImageManagerService(IOptions<AzureStorageSettings> blobStorageSettings) : IImageManagerService
    {
        private IOptions<AzureStorageSettings> _blobStorageSettings = blobStorageSettings;

        public async Task CreateContainersAsync()
        {
            var blobServiceClient = new BlobServiceClient(_blobStorageSettings.Value.ConnectionString);
            // Create the properties container if it doesn't exist (public read access for blobs)
            var propertiesContainerClient = blobServiceClient.GetBlobContainerClient(_blobStorageSettings.Value.PropertiesContainer);
            await propertiesContainerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
            // Create the users container if it doesn't exist (public read access for blobs)
            var usersContainerClient = blobServiceClient.GetBlobContainerClient(_blobStorageSettings.Value.UsersContainer);
            await usersContainerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string container)  {
            if (file == null) throw new ArgumentNullException(nameof(file));
            if (string.IsNullOrEmpty(file.FileName)) throw new ArgumentNullException(nameof(file.FileName));

            // Logic to upload the file to the specified container
            if (container == null) throw new ArgumentNullException(nameof(container));

            var blobContainerClient = new BlobContainerClient(_blobStorageSettings.Value.ConnectionString, container);
            var fileName = GenerateUniqueFileName(file.FileName);

            var blob = blobContainerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blob.UploadAsync(stream, overwrite: true);
            }

            var fileUrl = $"{container}/{fileName}";

            return fileUrl;
        }

        public string GetBlobUriWithSasAsync(string containerName, string blobName)
        {
            var blobServiceClient = new BlobServiceClient(_blobStorageSettings.Value.ConnectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var cleanBlobName = blobName.StartsWith($"{containerName}/")
                ? blobName[(containerName.Length + 1)..]
                : blobName;
            var blobClient = blobContainerClient.GetBlobClient(cleanBlobName);
            // Generate a SAS token for the blob
            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = cleanBlobName,
                Resource = "b", // Indicates that this is a blob resource
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(60)
            };
            // Set the permissions for the SAS token (e.g., read access)
            sasBuilder.SetPermissions(BlobSasPermissions.Read);
            // Generate the SAS token using the storage account's key
            var sasToken = sasBuilder.ToSasQueryParameters(new StorageSharedKeyCredential(
                _blobStorageSettings.Value.AccountName,
                _blobStorageSettings.Value.AccountKey)).ToString();
            // Construct the full URI with the SAS token
            var blobUriWithSas = $"{blobClient.Uri}?{sasToken}";
            return blobUriWithSas;
        }

        public List<string> GetBlobUrisWithSasAsync(string containerName, List<string> blobNames)
        {
            var blobServiceClient = new BlobServiceClient(_blobStorageSettings.Value.ConnectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);

            var blobUrisWithSas = new List<string>();

            foreach (var blobName in blobNames)
            {
                var cleanBlobName = blobName.StartsWith($"{containerName}/")
                ? blobName[(containerName.Length + 1)..]
                : blobName;
                var blobClient = blobContainerClient.GetBlobClient(cleanBlobName);
                // Generate a SAS token for the blob
                var sasBuilder = new BlobSasBuilder
                {
                    BlobContainerName = containerName,
                    BlobName = cleanBlobName,
                    Resource = "b", // Indicates that this is a blob resource
                    ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(60)
                };
                // Set the permissions for the SAS token (e.g., read access)
                sasBuilder.SetPermissions(BlobSasPermissions.Read);
                var sasToken = sasBuilder.ToSasQueryParameters(new StorageSharedKeyCredential(
                _blobStorageSettings.Value.AccountName,
                _blobStorageSettings.Value.AccountKey)).ToString();
                // Construct the full URI with the SAS token
                var blobUriWithSas = $"{blobClient.Uri}?{sasToken}";

                blobUrisWithSas.Add(blobUriWithSas);
            }
            return blobUrisWithSas;
        }

        public async Task<bool> DeleteAsync(string url) {
            if (string.IsNullOrEmpty(url)) throw new ArgumentNullException(nameof(url));
            // Logic to delete the file from Azure Blob Storage based on the provided URL
            var blobServiceClient = new BlobServiceClient(_blobStorageSettings.Value.ConnectionString);
            var parts = url.Split("/", 2);
            var blobName = parts[1];
            var containerName = parts[0];
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = blobContainerClient.GetBlobClient(blobName);
            return await blobClient.DeleteIfExistsAsync();
        }

        public string GetPublicUrl()
        {
            return _blobStorageSettings.Value.PublicUrlBase;
        }

        private string GenerateUniqueFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            return fileName;
        }
    }
}
