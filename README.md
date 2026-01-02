# Azure Blob Zip On The Fly

This project demonstrates how to create a zip file directly in Azure Blob Storage on the fly using .NET, without creating temporary local files or hitting block size limits.

## The Problem
When using the Azure SDK to write a zip file to a blob stream, wrapping it in `ZipArchive` causes `Flush()` to be called frequently. Each flush creates a new "block" in the blob. Since Azure Blobs have a limit of 50,000 blocks, zipping many small files can hit this limit quickly, even if the total size is small.

## The Solution
We use a custom `AvoidFlushStream` decorator that wraps the Azure Blob write stream and ignores calls to `Flush()`. This allows the `BlockBlobClient` to manage buffering and block uploads efficiently (default 4MB blocks), avoiding the 50,000 block limit.

## Prerequisites
- .NET 8.0 SDK or later
- An Azure Storage Account

## Setup
1. Clone the repository.
2. Navigate to the `AzureBlobZipOnTheFly` directory.
3. Build the project:
   ```bash
   dotnet build
   ```

## Usage
Set the `AZURE_STORAGE_CONNECTION_STRING` environment variable with your Azure Storage connection string.

**Mac/Linux:**
```bash
export AZURE_STORAGE_CONNECTION_STRING="your_connection_string_here"
dotnet run
```

**Windows (PowerShell):**
```powershell
$env:AZURE_STORAGE_CONNECTION_STRING="your_connection_string_here"
dotnet run
```

The program will:
1. Look for a `test-files` directory. If it doesn't exist, it creates 10 dummy text files.
2. Connect to the Azure Storage account.
3. Create a container named `zip-container` if it doesn't exist.
4. Zip the files from `test-files` directly into `zip-container/archive.zip` in Blob Storage, efficiently.
