using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Blobs.Models;

namespace AzureBlobZipOnTheFly
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Blob Zip On The Fly");

            // 1. Configuration
            string connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("Please set the AZURE_STORAGE_CONNECTION_STRING environment variable.");
                Console.WriteLine("Example: export AZURE_STORAGE_CONNECTION_STRING=\"DefaultEndpointsProtocol=https;AccountName=...\"");
                return;
            }

            string containerName = "zip-container";
            string blobName = "archive.zip";
            string sourceDirectory = "test-files";

            // 2. Setup Source Files
            if (!Directory.Exists(sourceDirectory))
            {
                Console.WriteLine($"Creating dummy files in {sourceDirectory}...");
                Directory.CreateDirectory(sourceDirectory);
                for (int i = 0; i < 10; i++)
                {
                    File.WriteAllText(Path.Combine(sourceDirectory, $"file_{i}.txt"), $"This is content for file {i}");
                }
            }
            var files = Directory.GetFiles(sourceDirectory);

            try
            {
                // 3. Azure Clients
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();
                var zipBlockClient = containerClient.GetBlockBlobClient(blobName);

                Console.WriteLine($"Zipping {files.Length} files to {containerName}/{blobName}...");

                // 4. Zip Logic
                var writeOptions = new BlockBlobOpenWriteOptions();


                // Use AvoidFlushStream to prevent small blocks
                using (var blobWriteStream = await zipBlockClient.OpenWriteAsync(true, writeOptions, CancellationToken.None))
                using (var wrappedStream = new AvoidFlushStream(blobWriteStream))
                using (var zipArchive = new ZipArchive(wrappedStream, ZipArchiveMode.Create))
                {
                    foreach (var file in files)
                    {
                        var fileName = Path.GetFileName(file);
                        Console.WriteLine($"Adding {fileName}...");
                        var entry = zipArchive.CreateEntry(fileName);

                        using var zipEntryStream = entry.Open();
                        using var localFileStream = File.OpenRead(file);
                        await localFileStream.CopyToAsync(zipEntryStream);
                    }
                }

                Console.WriteLine("Zip creation complete!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
