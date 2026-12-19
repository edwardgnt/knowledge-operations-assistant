using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnowledgeAssistant.Core.AI;
using OpenAI.Embeddings;

namespace KnowledgeAssistant.Infrastructure.AI
{
    public sealed class AzureOpenAIEmbeddingService : IEmbeddingService
    {
        private readonly EmbeddingClient _embeddingClient;

        public AzureOpenAIEmbeddingService(EmbeddingClient embeddingClient)
        {
            _embeddingClient = embeddingClient;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            OpenAIEmbedding embedding =
                await _embeddingClient.GenerateEmbeddingAsync(
                    text,
                    cancellationToken: cancellationToken);

            return embedding.ToFloats().ToArray();
        }
    }
}