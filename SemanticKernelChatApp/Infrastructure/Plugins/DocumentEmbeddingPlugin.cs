using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using SemanticKernelChatApp.Core.Entities;
using SemanticKernelChatApp.Core.Interfaces;
using SemanticKernelChatApp.Infrastructure.Configuration;
using SemanticKernelChatApp.Infrastructure.Services;
using System.ComponentModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

// Use alias to avoid conflict with Qdrant's Document class
using CoreDocument = SemanticKernelChatApp.Core.Entities.Document;

namespace SemanticKernelChatApp.Infrastructure.Plugins
{
    public class DocumentEmbeddingPlugin
    {
        private QdrantClient? _qdrantClient;
        private readonly IDocumentService _documentService;
        private readonly AppSettings _appSettings;
        private readonly ILogger<DocumentEmbeddingPlugin> _logger;
        private string _collectionName;

        public DocumentEmbeddingPlugin(
            IDocumentService documentService,
            AppSettings appSettings,
            ILogger<DocumentEmbeddingPlugin> logger)
        {
            _documentService = documentService;
            _appSettings = appSettings;
            _logger = logger;
            _collectionName = appSettings.Embeddings.CollectionName;
        }

        public void SetQdrantClient(QdrantClient qdrantClient, string collectionName)
        {
            _qdrantClient = qdrantClient;
            _collectionName = collectionName;
        }

        private async Task EnsureCollectionExistsAsync(int vectorSize)
        {
            try
            {
                
                    _logger.LogInformation(
                        "Creating Qdrant collection '{CollectionName}' with named vector 'default' (size {VectorSize})",
                        _collectionName, vectorSize
                    );

                    var vectorsConfig = new VectorParamsMap
                    {
                        Map =
                        {
                            ["default"] = new VectorParams
                            {
                                Size = (ulong)vectorSize,
                                Distance = Distance.Cosine
                            }
                        }
                    };

                // await _qdrantClient.RecreateCollectionAsync(
                //     _collectionName,
                //     vectorsConfig
                // );
                    
                    await _qdrantClient.RecreateCollectionAsync(
                    _collectionName,
                        new VectorParams
                        {
                            Size = (ulong)vectorSize,
                            Distance = Distance.Cosine
                        }
                    );


                    _logger.LogInformation(
                        "Created Qdrant collection '{CollectionName}' with named vector 'default' and size {VectorSize}",
                        _collectionName, vectorSize
                    );
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring Qdrant collection exists: {Message}", ex.Message);
                throw;
            }
    }



        [KernelFunction]
        [Description("Process a Word document and create embeddings for its content using AI-powered semantic chunking for better organization.")]
        public async Task<string> ProcessWordDocumentAsync(string filePath)
        {
            try
            {
                _logger.LogInformation("Processing Word document: {FilePath}", filePath);

                if (!await _documentService.FileExistsAsync(filePath))
                    return $"Error: File not found at path '{filePath}'";

                var extension = await _documentService.GetFileExtensionAsync(filePath);
                if (extension != ".docx" && extension != ".doc")
                    return $"Error: Unsupported file type '{extension}'. Only .docx and .doc files are supported.";

                var text = await _documentService.ExtractTextFromWordDocumentAsync(filePath);
                if (string.IsNullOrWhiteSpace(text))
                    return "Error: No text content found in the document.";

                var document = new CoreDocument
                {
                    Id = Guid.NewGuid().ToString(),
                    FileName = Path.GetFileName(filePath),
                    Content = text,
                    FilePath = filePath
                };

                var smartChunks = await _documentService.CreateSmartChunksAsync(document, _appSettings.Embeddings.ChunkSize);

                if (smartChunks.Count == 0)
                    return "Error: No chunks generated from the document.";

                // Generate first embedding to detect vector size and ensure collection exists
                var firstEmbedding = await _documentService.GenerateEmbeddingDirectAsync(smartChunks[0].Text);
                await EnsureCollectionExistsAsync(firstEmbedding.Length);

                foreach (var chunk in smartChunks)
                {
                    var embedding = chunk.Index == 0
                        ? firstEmbedding
                        : await _documentService.GenerateEmbeddingDirectAsync(chunk.Text);

                    var pointId = new PointId { Uuid = Guid.NewGuid().ToString() };

                    var point = new PointStruct
                    {
                        Id = pointId,
                        Vectors = embedding
                    };
                    

                    point.Payload.Add("text", chunk.Text);
                    point.Payload.Add("document_id", document.Id);
                    point.Payload.Add("chunk_index", chunk.Index);
                    point.Payload.Add("start_position", chunk.StartPosition);
                    point.Payload.Add("end_position", chunk.EndPosition);

                    await _qdrantClient.UpsertAsync(_collectionName, new List<PointStruct> { point });
                }

                _logger.LogInformation("Created {ChunkCount} chunks from document", smartChunks.Count);
                return $"Successfully processed '{Path.GetFileName(filePath)}'. Created {smartChunks.Count} chunks.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing document: {FilePath}", filePath);
                return $"Error processing document: {ex.Message}";
            }
        }

        [KernelFunction]
        [Description("Process a Word document using explicit AI-powered semantic chunking.")]
        public async Task<string> ProcessWordDocumentWithAIChunkingAsync(string filePath)
        {
            try
            {
                _logger.LogInformation("Processing Word document with AI chunking: {FilePath}", filePath);

                if (!await _documentService.FileExistsAsync(filePath))
                    return $"Error: File not found at path '{filePath}'";

                var extension = await _documentService.GetFileExtensionAsync(filePath);
                if (extension != ".docx" && extension != ".doc")
                    return $"Error: Unsupported file type '{extension}'. Only .docx and .doc files are supported.";

                var text = await _documentService.ExtractTextFromWordDocumentAsync(filePath);
                if (string.IsNullOrWhiteSpace(text))
                    return "Error: No text content found in the document.";

                var document = new CoreDocument
                {
                    Id = Guid.NewGuid().ToString(),
                    FileName = Path.GetFileName(filePath),
                    Content = text,
                    FilePath = filePath
                };

                var smartChunks = await _documentService.CreateSmartChunksAsync(document, _appSettings.Embeddings.ChunkSize);

                if (smartChunks.Count == 0)
                    return "Error: No chunks generated from the document.";

                // Generate first embedding to detect vector size and ensure collection exists
                var firstEmbedding = await _documentService.GenerateEmbeddingDirectAsync(smartChunks[0].Text);
                await EnsureCollectionExistsAsync(firstEmbedding.Length);

                foreach (var chunk in smartChunks)
                {
                    var embedding = chunk.Index == 0
                        ? firstEmbedding
                        : await _documentService.GenerateEmbeddingDirectAsync(chunk.Text);
            
                    var pointId = new PointId { Uuid = Guid.NewGuid().ToString() };
                    var point = new PointStruct
                    {
                        Id = pointId
                    };
                    point.Vectors = embedding;
                    point.Payload.Add("text", chunk.Text);
                    point.Payload.Add("document_id", document.Id);
                    point.Payload.Add("chunk_index", chunk.Index);
                    point.Payload.Add("start_position", chunk.StartPosition);
                    point.Payload.Add("end_position", chunk.EndPosition);

                    await _qdrantClient.UpsertAsync(_collectionName, new List<PointStruct> { point });
                }

                _logger.LogInformation("Created {ChunkCount} semantic chunks", smartChunks.Count);
                return $"Successfully processed '{Path.GetFileName(filePath)}'. Created {smartChunks.Count} semantic chunks.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing document with AI chunking: {FilePath}", filePath);
                return $"Error processing document: {ex.Message}";
            }
        }
    }
}
