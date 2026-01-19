using Amazon.S3;
using Amazon.S3.Model;
using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_common;
using foras_core_infrastructure.Constants;
using foras_core_infrastructure.Interfaces;

namespace foras_core_infrastructure;

public class FileStoreService(ICloudHelper cloudHelper) : IFileStoreService
{
    private const string ContentType = "application/json";
    public async Task<Result<Tuple<Stream, string>>> GetFileAsync(string containerName, string blobRelativePath)
    {
        string serviceUrl = cloudHelper.GetStorageServiceUri().ToString();
        string blobPath = $"{containerName}/{blobRelativePath}";
        string fileUrl = $"{serviceUrl}{blobPath}";

        using var httpClient = new HttpClient();

        var response = await httpClient.GetAsync(fileUrl);


        if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength == 0)
        {
            return Result<Tuple<Stream, string>>.Fail(Error.NullValue);
        }

        using var memoryStream = new MemoryStream();
        await response.Content.CopyToAsync(memoryStream);
        var byteArray = memoryStream.ToArray();

        var stream = new MemoryStream(byteArray);

        if (stream.Length == 0)
        {
            return Result<Tuple<Stream, string>>.Fail(Error.NullValue);
        }

        return Result<Tuple<Stream, string>>.Success(new(stream,
            response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream"));
    }

    public async Task<Result<string>> SaveAnalyzedResumeAsync(Stream fileStream, Guid applicationId)
    {
        var client = GetBlobServiceClient();
        string blobPath = $"{FIleStoreConstants.JobApplication}/results/{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()}.json";
        
        var request = new PutObjectRequest
        {
            BucketName = FIleStoreConstants.Foras,
            Key = blobPath,
            InputStream = fileStream,
            ContentType = ContentType,
            CannedACL = S3CannedACL.PublicRead
        };

        await client.PutObjectAsync(request);
        return Result<string>.Success($"{FIleStoreConstants.Foras}/{blobPath}");
    }

    public async Task<Result<string>> SaveParsedResumeAsync(Stream fileStream, Guid resumeId)
    {
        var client = GetBlobServiceClient();
        string blobPath = $"{FIleStoreConstants.Resumes}/results/{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()}.json";
        
        var request = new PutObjectRequest
        {
            BucketName = FIleStoreConstants.Foras,
            Key = blobPath,
            InputStream = fileStream,
            ContentType = ContentType,
            CannedACL = S3CannedACL.PublicRead
        };

        await client.PutObjectAsync(request);
        return Result<string>.Success($"{FIleStoreConstants.Foras}/{blobPath}");
    }

    private AmazonS3Client GetBlobServiceClient()
    {
        var accountAccessKey = cloudHelper.GetAccountAccessKey();
        var accountKey = cloudHelper.GetAccountKey();
        var blobUri = cloudHelper.GetStorageServiceUri();

        var client = new AmazonS3Client(accountAccessKey, accountKey, new AmazonS3Config()
        {
            ServiceURL = blobUri.ToString(),
            ForcePathStyle = true,
        });
        return client;
    }
}