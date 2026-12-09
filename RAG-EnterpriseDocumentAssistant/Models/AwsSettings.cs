namespace RAG_EnterpriseDocumentAssistant.Models
{
    public class AwsSettings
    {
        public const string SectionName = "AWS";

        public string Region { get; set; } = "us-east-1";

        public string Profile { get; set; } = "default";

        public S3Settings S3 { get; set; } = new();

        public BedrockSettings Bedrock { get; set; } = new();
    }

    public class S3Settings
    {
        public string BucketName { get; set; } = string.Empty;

        public string DocumentPrefix { get; set; }
            = "documents/";
    }

    public class BedrockSettings
    {
        public string EmbeddingModelId { get; set; }
            = "amazon.titan-embed-text-v2:0";

        public string ChatModelId { get; set; }
            = "amazon.nova-lite-v1:0";

        public int EmbeddingDimensions { get; set; } = 1024;
    }
}