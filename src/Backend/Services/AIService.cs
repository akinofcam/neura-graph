// AI Service - All AI/ML operations
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;

namespace NeuraGraph.Services
{
    public interface IAIService
    {
        Task<float[]> GenerateEmbeddingAsync(string text);
        Task<string> SummarizeContentAsync(string content);
        Task<string> AnalyzeSentimentAsync(string content);
        Task<List<string>> ExtractKeywordsAsync(string text);
        Task<string> GenerateResponseAsync(string prompt, List<MemoryNode> context);
        Task<List<string>> ExtractEntitiesAsync(string text);
    }

    public class AIService : IAIService
    {
        private readonly IKernel _kernel;
        private readonly ITextEmbeddingGenerationService _embeddingService;
        private readonly IChatCompletionService _chatService;
        private readonly ILogger<AIService> _logger;

        public AIService(
            IKernel kernel,
            ITextEmbeddingGenerationService embeddingService,
            IChatCompletionService chatService,
            ILogger<AIService> logger)
        {
            _kernel = kernel;
            _embeddingService = embeddingService;
            _chatService = chatService;
            _logger = logger;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    return Array.Empty<float>();

                var embeddings = await _embeddingService.GenerateEmbeddingAsync(text);
                return embeddings.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating embedding: {ex.Message}");
                throw;
            }
        }

        public async Task<string> SummarizeContentAsync(string content)
        {
            try
            {
                var prompt = @$"Summarize the following content in 2-3 sentences:
                
                {content}
                
                Summary:";

                var response = await _chatService.GetChatMessageContentAsync(new List<ChatMessageContent>
                {
                    new ChatMessageContent(AuthorRole.User, prompt)
                });

                return response.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error summarizing content: {ex.Message}");
                return content.Substring(0, Math.Min(200, content.Length)) + "...";
            }
        }

        public async Task<string> AnalyzeSentimentAsync(string content)
        {
            try
            {
                var prompt = @$"Analyze the sentiment of the following text and respond with ONLY ONE WORD: positive, neutral, or negative.
                
                Text: {content}
                
                Sentiment:";

                var response = await _chatService.GetChatMessageContentAsync(new List<ChatMessageContent>
                {
                    new ChatMessageContent(AuthorRole.User, prompt)
                });

                var sentiment = response.Content.ToLower().Trim();
                return sentiment switch
                {
                    var s when s.Contains("positive") => "positive",
                    var s when s.Contains("negative") => "negative",
                    _ => "neutral"
                };
            }
            catch
            {
                return "neutral";
            }
        }

        public async Task<List<string>> ExtractKeywordsAsync(string text)
        {
            try
            {
                var prompt = @$"Extract 5-10 key keywords from the following text, separated by commas:
                
                {text}
                
                Keywords:";

                var response = await _chatService.GetChatMessageContentAsync(new List<ChatMessageContent>
                {
                    new ChatMessageContent(AuthorRole.User, prompt)
                });

                return response.Content
                    .Split(',')
                    .Select(k => k.Trim())
                    .Where(k => !string.IsNullOrEmpty(k))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting keywords: {ex.Message}");
                return new List<string>();
            }
        }

        public async Task<string> GenerateResponseAsync(string prompt, List<MemoryNode> context)
        {
            try
            {
                var contextText = string.Join("\n\n", context.Select(m => $"- {m.Title}: {m.Summary}"));
                
                var fullPrompt = @$"Based on the following context, answer the user's question:
                
                Context:
                {contextText}
                
                User Question: {prompt}
                
                Answer:";

                var response = await _chatService.GetChatMessageContentAsync(new List<ChatMessageContent>
                {
                    new ChatMessageContent(AuthorRole.User, fullPrompt)
                });

                return response.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating response: {ex.Message}");
                throw;
            }
        }

        public async Task<List<string>> ExtractEntitiesAsync(string text)
        {
            try
            {
                var prompt = @$"Extract named entities (people, places, organizations, dates) from the following text:
                
                {text}
                
                Entities (comma-separated):";

                var response = await _chatService.GetChatMessageContentAsync(new List<ChatMessageContent>
                {
                    new ChatMessageContent(AuthorRole.User, prompt)
                });

                return response.Content
                    .Split(',')
                    .Select(e => e.Trim())
                    .Where(e => !string.IsNullOrEmpty(e))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting entities: {ex.Message}");
                return new List<string>();
            }
        }
    }
}
