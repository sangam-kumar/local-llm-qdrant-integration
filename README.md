# Semantic Kernel Chat Application

A .NET 8 console application that demonstrates local AI capabilities using Microsoft Semantic Kernel, Ollama, and Qdrant vector database.

## 🚀 Features

- 🤖 **Local AI Chat**: Powered by Ollama (no external API keys needed)
- 📄 **Document Processing**: Process Word documents with AI-powered chunking
- 🔍 **Vector Search**: Semantic search through documents using Qdrant
- 💬 **Conversation History**: Maintains chat history with configurable limits
- 🏗️ **Clean Architecture**: Proper separation of concerns
- 🔧 **Dependency Injection**: Properly configured services

## 📋 Prerequisites

- .NET 8 SDK
- [Ollama](https://ollama.ai/) installed and running locally
- [Qdrant](https://qdrant.tech/) vector database running

## ⚙️ Setup

### 1. Install Dependencies

```bash
# Install Ollama
curl -fsSL https://ollama.ai/install.sh | sh

# Install Qdrant (using Docker)
docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
```

### 2. Pull Ollama Models

```bash
ollama pull llama3.2
```

### 3. Build and Run

```bash
git clone <repository-url>
cd SemanticKernelChatApp
dotnet restore
dotnet build
dotnet run
```

> 📖 **For detailed setup and running instructions, see [SemanticKernelChatApp/README.md](SemanticKernelChatApp/README.md)**

## 🎯 Usage

### Quick Start Commands
```bash
# Start Ollama service
ollama serve

# Pre-load model (in another terminal)
ollama run llama3.2

# Run the application
dotnet run
```

### Basic Commands
- Type your message and press Enter to chat
- `exit` - Quit the application
- `clear` - Clear conversation history
- `history` - View conversation history

### Document Processing Examples

```
You: "Process this document: /path/to/document.docx"
AI: [Automatically processes document and creates embeddings]

You: "What does the document say about AI?"
AI: [Searches through document content and provides relevant sections]

You: "Search for information about maintenance"
AI: [Performs semantic search across all processed documents]
```

## ⚙️ Configuration

### appsettings.json

```json
{
  "Chat": {
    "SystemPrompt": "You are a helpful AI assistant...",
    "MaxConversationHistory": 10
  },
  "Embeddings": {
    "ChunkSize": 50,
    "ChunkOverlap": 200,
    "MaxResults": 10,
    "SimilarityThreshold": 0.6
  },
  "Ollama": {
    "Endpoint": "http://localhost:11434",
    "ModelName": "llama3.2"
  },
  "Qdrant": {
    "Host": "localhost",
    "Port": 6334,
    "CollectionName": "documents",
    "VectorSize": 3072
  }
}
```

## 🏗️ Architecture

```
SemanticKernelChatApp/
├── Core/           # Domain entities and interfaces
├── Infrastructure/ # Services, plugins, and DI configuration
├── Presentation/   # Console user interface
└── appsettings.json
```

## 🔧 Key Components

- **Ollama Integration**: Local LLM for chat completion and embeddings
- **Qdrant Vector Store**: High-performance vector database for document search
- **Document Processing**: AI-powered text chunking and embedding generation
- **Semantic Kernel**: Microsoft's AI orchestration framework

## 🚀 What's New

- ✅ **Local AI**: No more OpenAI API keys - everything runs locally
- ✅ **Qdrant Integration**: Fast vector similarity search
- ✅ **Smart Chunking**: AI-powered document segmentation
- ✅ **Automatic Function Calling**: AI automatically uses available functions

## 📝 License

This project is for educational and demonstration purposes. 