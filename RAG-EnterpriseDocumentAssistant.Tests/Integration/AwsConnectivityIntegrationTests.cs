
using Amazon;
using Amazon.S3;
using Amazon.BedrockRuntime;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;
using Amazon.Extensions.NETCore.Setup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace RAG_EnterpriseDocumentAssistant.Tests.Integration
{
    public class AwsConnectivityIntegrationTests
    {
        private ServiceProvider CreateAwsServiceProvider()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["AWS:Profile"] = "default",
                        ["AWS:Region"] = "us-east-1"
                    })
                .Build();

            var services = new ServiceCollection();

            var awsOptions = configuration.GetAWSOptions();

            services.AddDefaultAWSOptions(awsOptions);

            services.AddAWSService<IAmazonS3>();

            services.AddAWSService<IAmazonBedrockRuntime>();

            services.AddAWSService<IAmazonSecurityTokenService>();

            return services.BuildServiceProvider();
        }

        [Fact]
        [Trait("Category", "AWSIntegration")]
        public async Task AwsSdk_ValidSsoProfile_ReturnsCallerIdentity()
        {
            // Arrange
            using var provider = CreateAwsServiceProvider();

            var stsClient = provider.GetRequiredService
                <IAmazonSecurityTokenService>();

            // Act
            var response = await stsClient.GetCallerIdentityAsync(
                new GetCallerIdentityRequest());

            // Assert
            Assert.NotNull(response);

            Assert.Matches(@"^\d{12}$", response.Account);

            Assert.False(string.IsNullOrWhiteSpace(response.Arn));

            Assert.StartsWith("arn:aws:", response.Arn);

            Assert.False(string.IsNullOrWhiteSpace(response.UserId));
        }

        [Fact]
        [Trait("Category", "AWSIntegration")]
        public void AwsSdk_RegisteredClients_ResolveSuccessfully()
        {
            // Arrange
            using var provider = CreateAwsServiceProvider();

            // Act
            var s3Client =
                provider.GetRequiredService<IAmazonS3>();

            var bedrockClient =
                provider.GetRequiredService<IAmazonBedrockRuntime>();

            var stsClient =
                provider.GetRequiredService<IAmazonSecurityTokenService>();

            // Assert
            Assert.NotNull(s3Client);

            Assert.NotNull(bedrockClient);

            Assert.NotNull(stsClient);
        }
    }
}
