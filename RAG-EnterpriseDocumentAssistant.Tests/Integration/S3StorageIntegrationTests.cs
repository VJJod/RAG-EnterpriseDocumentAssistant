
using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;
using RAG_EnterpriseDocumentAssistant.Services.Storage;
using System.Text;
using Xunit;
using RAG_EnterpriseDocumentAssistant.Models;

namespace RAG_EnterpriseDocumentAssistant.Tests.Integration
{
    public class S3StorageIntegrationTests
    {
        private ServiceProvider CreateServiceProvider()
        {
            var bucketName =
                Environment.GetEnvironmentVariable("AWS_TEST_BUCKET");

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                throw new InvalidOperationException(
                    "Set AWS_TEST_BUCKET before running integration tests.");
            }

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["AWS:Profile"] = "default",
                        ["AWS:Region"] = "us-east-1",
                        ["AWS:S3:BucketName"] = bucketName
                    })
                .Build();

            var services = new ServiceCollection();

            var awsOptions = configuration.GetAWSOptions();

            services.AddDefaultAWSOptions(awsOptions);

            services.AddAWSService<IAmazonS3>();

            services.Configure<AwsSettings>(
                configuration.GetSection(
                    AwsSettings.SectionName));

            services.AddSingleton<
                IS3StorageService,
                S3StorageService>();

            return services.BuildServiceProvider();
        }

        [Fact]
        [Trait("Category", "S3Integration")]
        public async Task S3Storage_UploadDownloadDelete_Works()
        {
            using var provider = CreateServiceProvider();

            var storage = provider.GetRequiredService<
                IS3StorageService>();

            var objectKey =
                $"integration-tests/{Guid.NewGuid()}.txt";

            var expectedContent =
                "EnterpriseDocumentAssistant S3 integration test";

            var expectedBytes = Encoding.UTF8.GetBytes(
                expectedContent);

            try
            {
                // Arrange and upload
                using var uploadStream =
                    new MemoryStream(expectedBytes);

                await storage.UploadAsync(
                    objectKey,
                    uploadStream,
                    "text/plain");

                // Download
                await using var downloadedStream =
                    await storage.DownloadAsync(objectKey);

                using var reader = new StreamReader(
                    downloadedStream);

                var actualContent =
                    await reader.ReadToEndAsync();

                Assert.Equal(
                    expectedContent,
                    actualContent);

                // Delete
                await storage.DeleteAsync(objectKey);
            }
            finally
            {
                // Cleanup even when an assertion fails
                await storage.DeleteAsync(objectKey);
            }
        }
    }
}
