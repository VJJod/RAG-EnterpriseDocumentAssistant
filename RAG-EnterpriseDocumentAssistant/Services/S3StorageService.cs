
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Services.Storage
{
    public class S3StorageService : IS3StorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly AwsSettings _awsSettings;
        private readonly ILogger<S3StorageService> _logger;

        public S3StorageService(
            IAmazonS3 s3Client,
            IOptions<AwsSettings> awsOptions,
            ILogger<S3StorageService> logger)
        {
            _s3Client = s3Client;
            _awsSettings = awsOptions.Value;
            _logger = logger;

            if (string.IsNullOrWhiteSpace(
                _awsSettings.S3.BucketName))
            {
                throw new InvalidOperationException(
                    "AWS S3 bucket name is not configured.");
            }
        }

        public async Task UploadAsync(
            string objectKey,
            Stream content,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);
            ArgumentNullException.ThrowIfNull(content);
            ArgumentException.ThrowIfNullOrWhiteSpace(contentType);

            if (content.CanSeek)
            {
                content.Position = 0;
            }

            var request = new PutObjectRequest
            {
                BucketName = _awsSettings.S3.BucketName,
                Key = objectKey,
                InputStream = content,
                ContentType = contentType,
                AutoCloseStream = false,
                ServerSideEncryptionMethod =
                    ServerSideEncryptionMethod.AES256
            };

            await _s3Client.PutObjectAsync(
                request,
                cancellationToken);

            _logger.LogInformation(
                "Document uploaded to S3. Key: {ObjectKey}",
                objectKey);
        }

        public async Task<Stream> DownloadAsync(
            string objectKey,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);

            using var response = await _s3Client.GetObjectAsync(
                _awsSettings.S3.BucketName,
                objectKey,
                cancellationToken);

            var memoryStream = new MemoryStream();

            try
            {
                await response.ResponseStream.CopyToAsync(
                    memoryStream,
                    cancellationToken);

                memoryStream.Position = 0;

                _logger.LogInformation(
                    "Document downloaded from S3. Key: {ObjectKey}",
                    objectKey);

                return memoryStream;
            }
            catch
            {
                await memoryStream.DisposeAsync();
                throw;
            }
        }

        public async Task DeleteAsync(
            string objectKey,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);

            await _s3Client.DeleteObjectAsync(
                _awsSettings.S3.BucketName,
                objectKey,
                cancellationToken);

            _logger.LogInformation(
                "Document deleted from S3. Key: {ObjectKey}",
                objectKey);
        }
    }
}
