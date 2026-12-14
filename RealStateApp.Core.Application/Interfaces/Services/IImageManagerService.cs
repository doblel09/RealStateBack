using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Core.Application.Interfaces.Services
{
    public interface IImageManagerService
    {
        /// <summary>
        /// Creates the necessary containers in Azure Blob Storage if they do not already exist.
        /// </summary>
        /// <returns></returns>
        Task CreateContainersAsync();
        /// <summary>
        /// Uploads a file to the specified container in Azure Blob Storage.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        Task<string> UploadFileAsync(IFormFile file, string container);
        /// <summary>
        /// Deletes a file from Azure Blob Storage based on the provided URL.
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string url);
        /// <summary>
        /// Generates a URI with a Shared Access Signature (SAS) for the specified blob in Azure Blob Storage, allowing temporary access to the blob.
        /// </summary>
        /// <param name="containerName"></param>
        /// <param name="blobName"></param>
        /// <returns></returns>
        string GetBlobUriWithSasAsync(string containerName, string blobName);
        /// <summary>
        /// Generate multiple URIs with Shared Access Signatures (SAS) for the specified blobs in Azure Blob Storage, allowing temporary access to the blobs.
        /// </summary>
        List<string> GetBlobUrisWithSasAsync(string containerName, List<string> blobNames);
        /// <summary>
        /// Gets the public URL of the Azure Blob Storage account, which can be used to access blobs without authentication.
        /// </summary>
        string GetPublicUrl();
    }
}
