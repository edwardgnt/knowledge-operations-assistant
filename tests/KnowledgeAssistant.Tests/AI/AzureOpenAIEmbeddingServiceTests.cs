
using KnowledgeAssistant.Infrastructure.AI;
using OpenAI.Embeddings;
using System.ClientModel;

namespace KnowledgeAssistant.Tests.AI;

public sealed class AzureOpenAIEmbeddingServiceTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public async Task GenerateEmbeddingAsync_BlankText_ThrowsArgumentException(
        string text)
    {
        // Arrange
        var client = new FakeEmbeddingClient();
        var service = new AzureOpenAIEmbeddingService(client);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.GenerateEmbeddingAsync(text));

        Assert.Equal("text", exception.ParamName);
    }

    private sealed class FakeEmbeddingClient : EmbeddingClient
    {
        public FakeEmbeddingClient()
            : base("embedding-test", "not-a-real-key")
        {
        }

        public override Task<ClientResult<OpenAIEmbedding>>
            GenerateEmbeddingAsync(
                string input,
                EmbeddingGenerationOptions options = null!,
                CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException(
                "The embedding client should not be called.");
        }
    }
}
