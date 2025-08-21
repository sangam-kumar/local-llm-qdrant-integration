using Microsoft.SemanticKernel;
using Qdrant.Client;
using SemanticKernelChatApp.Core.Interfaces;
using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SemanticKernelChatApp.Infrastructure.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Qdrant.Client.Grpc;

namespace SemanticKernelChatApp.Infrastructure.Plugins
{
    public class VectorSearchPlugin
    {
        private readonly QdrantClient _qdrantClient;
        private readonly string _collectionName;
        private readonly IDocumentService _documentService;
        private readonly ILogger<VectorSearchPlugin> _logger;

        public VectorSearchPlugin(
            QdrantClient qdrantClient,
            string collectionName,
            IDocumentService documentService,
            ILogger<VectorSearchPlugin> logger)
        {
            _qdrantClient = qdrantClient;
            _collectionName = collectionName;
            _documentService = documentService;
            _logger = logger;
        }

        [KernelFunction("SearchVectorStore")]
        [Description("This is used to search the document store using a user query and return result based on what is stored in the vector store.")]
        public async Task<string> SearchVectorStoreAsync(
            [Description("User query to search the document store")] string query,
            [Description("Number of top results to return")] int topK = 10)
        {
            try
            {
                _logger.LogInformation("Searching vector store for query: {Query}", query);

                // Generate embedding for the query
                var queryEmbedding = await _documentService.GenerateEmbeddingDirectAsync(query);
                _logger.LogInformation("Generated query embedding with {Dimensions} dimensions", queryEmbedding.Length);

                // Execute search with the correct API for version 1.15.0
                var searchResults = await _qdrantClient.SearchAsync(
                    _collectionName,
                    queryEmbedding,
                    limit: (ulong)topK
                );

                var resultCount = searchResults?.Count ?? 0;
                _logger.LogInformation("Found {Count} search results", resultCount);

                if (searchResults != null && searchResults.Any())
                {
                    var results = new List<string>();

                    foreach (var result in searchResults)
                    {
                        if (result.Payload != null && 
                            result.Payload.TryGetValue("text", out var text) && 
                            text != null)
                        {
                            var score = result.Score;
                            var documentId = result.Payload.TryGetValue("document_id", out var docId) ? docId?.ToString() : "Unknown";
                            var chunkIndex = result.Payload.TryGetValue("chunk_index", out var chunkIdx) ? chunkIdx?.ToString() : "Unknown";
                            Console.WriteLine(text);
                            results.Add($"Score: {score:F3} | Doc: {documentId} | Chunk: {chunkIndex}\n{text}");
                        }
                    }

                    return string.Join("\n\n---\n\n", results);
                }
                else
                {
                    return "No relevant documents found for your query.";
                }
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error searching vector store");
                return $"Error searching vector store: {ex.Message}";
            }
        }
    }
}