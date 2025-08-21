using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;

namespace SemanticKernelChatApp.Infrastructure.Services;

public class OllamaChatCompletionService : IChatCompletionService
{
    private readonly string _endpoint;
    private readonly string _modelName;
    private readonly HttpClient _httpClient;

    public OllamaChatCompletionService(string endpoint, string modelName)
    {
        _endpoint = endpoint.TrimEnd('/');
        _modelName = modelName;
        _httpClient = new HttpClient();
    }

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

    public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
        ChatHistory messages,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        var ollamaMessages = messages.Select(m => new
        {
            role = m.Role.ToString().ToLower(),
            content = m.Content
        }).ToList();

        var requestBody = new
        {
            model = _modelName,
            messages = ollamaMessages
        };

        var response = await _httpClient.PostAsync(
            $"{_endpoint}/api/chat",
            new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var responseString = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(responseString);
        var content = doc.RootElement.GetProperty("message").GetProperty("content").GetString();
        var role = doc.RootElement.GetProperty("message").GetProperty("role").GetString();

        // Parse the role string to AuthorRole enum
        var authorRole = role?.ToLower() switch
        {
            "user" => AuthorRole.User,
            "assistant" => AuthorRole.Assistant,
            "system" => AuthorRole.System,
            _ => AuthorRole.Assistant
        };

        return new List<ChatMessageContent> { new ChatMessageContent(authorRole, content ?? string.Empty) };
    }

    public async IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
        ChatHistory messages,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // For simplicity, just call the non-streaming version and wrap the result
        var result = await GetChatMessageContentsAsync(messages, executionSettings, kernel, cancellationToken);
        var firstResult = result.FirstOrDefault();
        if (firstResult != null)
        {
            yield return new StreamingChatMessageContent(firstResult.Role, firstResult.Content);
        }
    }
} 