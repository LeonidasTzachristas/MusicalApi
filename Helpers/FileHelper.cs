using Azure.Storage.Blobs;

namespace MusicalApi.Helpers;

public static class FileHelper
{
    public static async Task<string> UploadImage(IFormFile file)
    {
        // Connection string for azure account and container name
        const string connectionString = "***";
        const string containerName = "songscover";

        BlobContainerClient blobContainerClient = new BlobContainerClient(connectionString, containerName);
        BlobClient blobClient = blobContainerClient.GetBlobClient(file.FileName);
        var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        memoryStream.Position = 0;
        try
        {
            await blobClient.UploadAsync(memoryStream);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return blobClient.Uri.AbsoluteUri;
    }
    
    public static async Task<string> UploadAudio(IFormFile file)
    {
        // Connection string for azure account and container name
        const string connectionString = "***";
        const string containerName = "audiofiles";

        BlobContainerClient blobContainerClient = new BlobContainerClient(connectionString, containerName);
        BlobClient blobClient = blobContainerClient.GetBlobClient(file.FileName);
        var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        memoryStream.Position = 0;
        await blobClient.UploadAsync(memoryStream);
        return blobClient.Uri.AbsoluteUri;
    }
}