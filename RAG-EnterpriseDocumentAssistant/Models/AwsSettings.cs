namespace RAG_EnterpriseDocumentAssistant.Models
{
	public class AwsSettings
	{
		public string Region { get; set; } = "us-west-2";

		public string S3BucketName { get; set; } = string.Empty;

		public string EmbeddingModelId { get; set; } ="amazon.titan-embed-text-v2:0";

		public string ChatModelId { get; set; } ="amazon.nova-lite-v1:0";

		public int VectorDimensions { get; set; } = 1024;
	}
}
