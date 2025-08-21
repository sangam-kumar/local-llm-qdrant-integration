using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using Qdrant.Client;

using SemanticKernelChatApp.Core.Interfaces;
using SemanticKernelChatApp.Core.UseCases;
using SemanticKernelChatApp.Infrastructure.Configuration;
using SemanticKernelChatApp.Infrastructure.Plugins;
using SemanticKernelChatApp.Infrastructure.Services;
using SemanticKernelChatApp.Presentation.Console;

namespace SemanticKernelChatApp.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register configuration
        var appSettings = new AppSettings();
        configuration.Bind(appSettings);
        services.AddSingleton(appSettings);
        
        // Register Infrastructure Services FIRST (before Kernel registration)
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IDocumentService, DocumentService>();
        
        // Register Ollama Chat Completion Service
        services.AddSingleton<IChatCompletionService>(provider =>
        {
            var ollama = appSettings.Ollama;
            return new Microsoft.SemanticKernel.Connectors.Ollama.OllamaChatCompletionService(
                modelId: ollama.ModelName,
                endpoint: new Uri(ollama.Endpoint)
            );
        });
        
        // NEW: Register Qdrant client
        services.AddSingleton<QdrantClient>(provider =>
        {
            var qdrantSettings = appSettings.Qdrant;
            var client = new QdrantClient(qdrantSettings.Host, qdrantSettings.Port);
            
            // Force HTTP/1.1 if HTTP/2 causes issues
            // client.HttpClient.DefaultRequestVersion = new Version(1, 1);
            
            return client;
        });
        
        // Register Semantic Kernel with Qdrant vector store
        services.AddSingleton<Kernel>(provider =>
        {
            // Create Kernel Builder
            var builder = Kernel.CreateBuilder();

            // Add Ollama chat completion service with function calling support
            var ollama = appSettings.Ollama;
            builder.AddOllamaChatCompletion(
                modelId: ollama.ModelName,
                endpoint: new Uri(ollama.Endpoint)
            );
           
            
            // NEW: Create Qdrant client instead of InMemoryVectorStore
            var qdrantClient = new QdrantClient(appSettings.Qdrant.Host, appSettings.Qdrant.Port);
            
            builder.Plugins.AddFromObject(new TimePlugin());
            
            // Create and import the document plugin directly
            var documentPlugin = new DocumentEmbeddingPlugin(
                provider.GetRequiredService<IDocumentService>(),
                provider.GetRequiredService<AppSettings>(),
                provider.GetRequiredService<ILogger<DocumentEmbeddingPlugin>>()
            );
            
            // NEW: Pass Qdrant client instead of InMemoryVectorStore
            var vectorPlugin = new VectorSearchPlugin(
                qdrantClient, 
                appSettings.Qdrant.CollectionName,
                provider.GetRequiredService<IDocumentService>(),
                provider.GetRequiredService<ILogger<VectorSearchPlugin>>()
            );
            
            // Set the Qdrant client instead of vector store
            documentPlugin.SetQdrantClient(qdrantClient, appSettings.Qdrant.CollectionName);
            builder.Plugins.AddFromObject(documentPlugin);
            builder.Plugins.AddFromObject(vectorPlugin);

            var kernel = builder.Build();
            return kernel;
        });



        // Register Core Use Cases
        services.AddScoped<ChatUseCase>();

        // Register Presentation Layer
        services.AddScoped<ChatConsoleApp>();

        return services;
    }
} 