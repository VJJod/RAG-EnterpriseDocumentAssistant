
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using Microsoft.Extensions.Options;
using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Services
{
    public class ChatService : IChatService
    {
        private readonly IAmazonBedrockRuntime _bedrockClient;
        private readonly AwsSettings _awsSettings;
        private readonly ILogger<ChatService> _logger;

        private static readonly List<ChatMessage> Messages = [];

        public ChatService(
            IAmazonBedrockRuntime bedrockClient,
            IOptions<AwsSettings> awsOptions,
            ILogger<ChatService> logger)
        {
            _bedrockClient = bedrockClient;
            _awsSettings = awsOptions.Value;
            _logger = logger;
        }


        /// <summary>
        /// Submits a user question to Amazon Bedrock using the Converse API,
        /// retrieves the AI-generated response, and stores both messages
        /// in the application's in-memory conversation history.
        /// </summary>
        /// <param name="question">
        /// The question or prompt submitted by the user.
        /// </param>
        /// <returns>
        /// A <see cref="ChatMessage"/> containing the assistant's
        /// AI-generated response.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the supplied question is null, empty, or whitespace.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when Amazon Bedrock returns an empty response.
        /// </exception>
        /// <exception cref="AmazonBedrockRuntimeException">
        /// Thrown when the Amazon Bedrock API request fails.
        /// </exception>
        public async Task<ChatMessage> AskAsync(string question)
        {
            // Validate the incoming question to prevent invalid requests
            // from being submitted to Amazon Bedrock.
            if (string.IsNullOrWhiteSpace(question))
            {
                throw new ArgumentException(
                    "Question cannot be empty.",
                    nameof(question));
            }

            // Create a chat message representing the user's question.
            var userMessage = new ChatMessage
            {
                Role = "User",
                Message = question
            };

            // Add the user's message to the conversation history.
            // Lock ensures thread-safe access to the shared message collection.
            lock (Messages)
            {
                Messages.Add(userMessage);
            }

            try
            {
                // Build the Amazon Bedrock Converse API request.
                // The model ID is retrieved from application configuration.
                var request = new ConverseRequest
                {
                    ModelId = _awsSettings.Bedrock.ChatModelId,

                    // Provide the user's question as the conversation input.
                    Messages = new List<Message>
            {
                new Message
                {
                    // Specify the sender of the conversation message.
                    Role = ConversationRole.User,

                    // Bedrock Converse API accepts message content
                    // through a collection of content blocks.
                    Content = new List<ContentBlock>
                    {
                        new ContentBlock
                        {
                            Text = question
                        }
                    }
                }
            },

                    // Configure the model's response generation parameters.
                    InferenceConfig = new InferenceConfiguration
                    {
                        // Maximum number of tokens allowed in the response.
                        MaxTokens = 1000,

                        // Controls response randomness.
                        // Lower values generally produce more focused responses.
                        Temperature = 0.3F,

                        // Controls nucleus sampling for response generation.
                        TopP = 0.9F
                    }
                };

                // Send the request to Amazon Bedrock asynchronously.
                // The configured foundation model processes the question
                // and generates an AI response.
                var response = await _bedrockClient.ConverseAsync(request);

                // Extract the generated text from the first response content block.
                // Null-conditional operators protect against missing response data.
                var answer = response.Output?
                    .Message?
                    .Content?
                    .FirstOrDefault()?
                    .Text;

                // Validate the response before returning it to the application.
                if (string.IsNullOrWhiteSpace(answer))
                {
                    throw new InvalidOperationException(
                        "Amazon Bedrock returned an empty response.");
                }

                // Create a chat message containing the AI-generated answer.
                var assistantMessage = new ChatMessage
                {
                    Role = "Assistant",
                    Message = answer
                };

                // Store the assistant's response in conversation history.
                // Lock prevents concurrent requests from modifying the collection
                // simultaneously.
                lock (Messages)
                {
                    Messages.Add(assistantMessage);
                }

                // Record successful response generation for application monitoring.
                _logger.LogInformation(
                    "Amazon Bedrock successfully generated a response.");

                // Return the actual response generated by Amazon Bedrock.
                return assistantMessage;
            }
            catch (AmazonBedrockRuntimeException ex)
            {
                // Log AWS-specific failures, including model access,
                // authorization, throttling, and service errors.
                _logger.LogError(
                    ex,
                    "Amazon Bedrock request failed. Model: {ModelId}",
                    _awsSettings.Bedrock.ChatModelId);

                // Preserve the original exception so the calling layer
                // can handle or report the failure appropriately.
                throw;
            }
        }


        public Task<List<ChatMessage>> GetHistoryAsync()
        {
            lock (Messages)
            {
                return Task.FromResult(Messages.ToList());
            }
        }
    }
}
