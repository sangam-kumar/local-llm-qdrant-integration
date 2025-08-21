# Semantic Kernel Chat Application

A console application built with .NET 8 that demonstrates the integration of Microsoft Semantic Kernel with automatic document processing capabilities. The application follows Clean Architecture principles for maintainability and testability.

## Architecture Overview

This application follows Clean Architecture principles with the following layers:

### Core Layer
- **Entities**: Domain models (`ChatMessage`)
- **Interfaces**: Core business interfaces (`IChatService`)
- **Use Cases**: Business logic implementation (`ChatUseCase`)

### Infrastructure Layer
- **Configuration**: Strongly-typed configuration classes (`AppSettings`)
- **Services**: External service implementations (`ChatService`, `DocumentService`)
- **Plugins**: Semantic Kernel plugins (`DocumentEmbeddingPlugin`)
- **DependencyInjection**: Service registration and DI configuration including Semantic Kernel registration

### Presentation Layer
- **Console**: User interface implementation (`ChatConsoleApp`)

## Features

- 🤖 **AI Chat**: Powered by OpenAI through Microsoft Semantic Kernel
- 📄 **Automatic Document Processing**: Process Word documents with natural language commands
- 🔍 **Intelligent Search**: Semantic search through document content with automatic function calling
- 💬 **Conversation History**: Maintains chat history with configurable limits
- 🏗️ **Clean Architecture**: Proper separation of concerns and dependency inversion
- ⚙️ **Configuration**: Flexible configuration through appsettings.json and user secrets
- 🔧 **Proper DI**: Semantic Kernel properly registered in dependency injection container
- 🚀 **Automatic Plugin Triggering**: AI automatically calls document functions when needed

## Prerequisites

- .NET 8 SDK
- OpenAI API key

## Setup Instructions

### 1. Clone and Build

```bash
git clone <repository-url>
cd SK
dotnet build
```

### 2. Configure OpenAI

Add your OpenAI API key to `appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key-here",
    "ModelName": "gpt-3.5-turbo",
    "MaxTokens": 1000,
    "EmbeddingModelName": "text-embedding-ada-002"
  }
}
```

## Usage

### Running the Application

```bash
dotnet run --project SemanticKernelChatApp
```

### Available Commands

- Type your message and press Enter to chat with the AI
- `exit` - Quit the application
- `clear` - Clear conversation history
- `history` - View conversation history

### Automatic Document Processing

The AI automatically handles document processing when you use natural language. No need to call functions manually!

**Examples:**
```
You: "Process this document: C:\Documents\report.docx"
AI: [Automatically calls ProcessWordDocumentAsync and processes the document]

You: "What does the document say about AI?"
AI: [Automatically calls SearchDocumentsAsync and searches for AI-related content]

You: "What documents have you processed?"
AI: [Automatically calls ListProcessedDocumentsAsync and shows available documents]

You: "Remove document.docx from memory"
AI: [Automatically calls RemoveDocumentAsync and removes the document]
```

### Example Session

```
=== Semantic Kernel Chat Application ===
Type 'exit' to quit, 'clear' to clear history, 'history' to view conversation history

You: Hello, how are you?
AI: Hello! I'm doing well, thank you for asking. I'm here to help you with any questions or tasks you might have. How can I assist you today?

You: Can you help me process a Word document?
AI: Absolutely! I can help you process Word documents and search through their content. Just tell me the file path and I'll handle the rest automatically.

You: Process this document: C:\Documents\sample.docx
AI: Successfully processed 'sample.docx'. Created 5 embeddings from 5 text chunks.

You: What does the document say about artificial intelligence?
AI: Found the following relevant document sections:

**Source: sample.docx (Chunk 1)**

The document discusses artificial intelligence in the context of modern business applications. It covers machine learning algorithms, neural networks, and their practical applications in various industries...

You: What other documents have you processed?
AI: Documents have been processed. Use SearchDocumentsAsync to search through them.

You: exit
Goodbye!
```

## Configuration Options

### OpenAI Settings

| Setting | Description | Default |
|---------|-------------|---------|
| `ApiKey` | Your OpenAI API key | Required |
| `ModelName` | OpenAI model to use | `gpt-3.5-turbo` |
| `MaxTokens` | Maximum tokens per response | `1000` |
| `EmbeddingModelName` | OpenAI embedding model | `text-embedding-ada-002` |

### Chat Settings

| Setting | Description | Default |
|---------|-------------|---------|
| `SystemPrompt` | System prompt for the AI | `"You are a helpful AI assistant..."` |
| `MaxConversationHistory` | Maximum conversation history items | `10` |

### Embedding Settings

| Setting | Description | Default |
|---------|-------------|---------|
| `CollectionName` | Name of the memory collection | `"documents"` |
| `ChunkSize` | Number of words per text chunk | `1000` |
| `ChunkOverlap` | Number of overlapping words between chunks | `200` |
| `MaxResults` | Maximum search results returned | `5` |
| `SimilarityThreshold` | Minimum similarity score for search results | `0.7` |

## Project Structure

```
SemanticKernelChatApp/
├── Core/
│   ├── Entities/
│   │   └── ChatMessage.cs
│   ├── Interfaces/
│   │   └── IChatService.cs
│   └── UseCases/
│       └── ChatUseCase.cs
├── Infrastructure/
│   ├── Configuration/
│   │   └── AppSettings.cs
│   ├── DependencyInjection/
│   │   └── ServiceCollectionExtensions.cs
│   ├── Plugins/
│   │   └── DocumentEmbeddingPlugin.cs
│   └── Services/
│       ├── ChatService.cs
│       ├── DocumentService.cs
│       └── IDocumentService.cs
├── Presentation/
│   └── Console/
│       └── ChatConsoleApp.cs
├── appsettings.json
├── Program.cs
└── SemanticKernelChatApp.csproj
```

## Dependencies

- **Microsoft.SemanticKernel**: Core AI functionality
- **Microsoft.SemanticKernel.Connectors.OpenAI**: OpenAI integration
- **DocumentFormat.OpenXml**: Word document processing
- **Microsoft.Extensions.Configuration**: Configuration management
- **Microsoft.Extensions.DependencyInjection**: Dependency injection
- **Microsoft.Extensions.Logging**: Logging framework

## Development

### Adding New Features

1. **Core Layer**: Add new entities, interfaces, or use cases
2. **Infrastructure Layer**: Implement services and plugins
3. **Presentation Layer**: Update user interface
4. **Dependency Injection**: Register new services in `ServiceCollectionExtensions`

### Plugin Development

The `DocumentEmbeddingPlugin` demonstrates how to create Semantic Kernel plugins:

```csharp
[KernelFunction]
[Description("Process a Word document and create embeddings")]
public async Task<string> ProcessWordDocumentAsync(string filePath)
{
    // Implementation
}
```

## Troubleshooting

### Common Issues

1. **Missing API Key**: Ensure your OpenAI API key is configured in `appsettings.json`
2. **Document Processing Errors**: Check file paths and ensure documents are accessible
3. **Build Warnings**: Evaluation warnings are suppressed for development purposes

### Logging

The application uses structured logging. Check console output for detailed error information.

## License

This project is for educational and demonstration purposes. 