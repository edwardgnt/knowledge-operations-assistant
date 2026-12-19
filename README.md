
# Knowledge & Operations Assistant

A .NET 10 AI-powered knowledge and operations assistant designed to demonstrate Retrieval-Augmented Generation (RAG), Azure OpenAI integration, semantic search, and controlled AI orchestration.

The project is developed incrementally with an emphasis on maintainability, dependency inversion, automated testing, secure configuration, and professional software engineering practices.

## Project Status

Under active development. The application currently supports direct OpenAI and Azure OpenAI chat integration, Markdown document ingestion, document chunking, and Azure OpenAI embedding generation.

The next milestone is vector similarity search and retrieval, leading to grounded RAG responses with source citations.

## Technology Stack

| Technology | Purpose |
| --- | --- |
| .NET 10 | Application platform |
| C# | Primary programming language |
| ASP.NET Core Web API | REST API and dependency injection |
| OpenAI .NET SDK | Chat and embedding client integration |
| OpenAI | Direct LLM provider |
| Azure OpenAI | Azure-hosted chat and embedding models |
| Microsoft Foundry | AI model deployment and management |
| xUnit | Automated testing |
| GitHub Actions | Continuous integration |
| .NET User Secrets | Local development credential management |

## Architecture

The solution separates HTTP concerns, application contracts, and infrastructure implementations to keep external dependencies isolated from application logic.

```text
KnowledgeAssistant/
├── .github/
│   └── workflows/
│       └── ci.yml
├── data/
│   └── documents/
│       └── refund-policy.md
├── src/
│   ├── KnowledgeAssistant.Api/
│   ├── KnowledgeAssistant.Core/
│   └── KnowledgeAssistant.Infrastructure/
├── tests/
│   └── KnowledgeAssistant.Tests/
├── KnowledgeAssistant.slnx
└── README.md
```

### Application Layers

| Layer | Responsibility |
| --- | --- |
| API | HTTP endpoints, request validation, configuration, dependency injection |
| Core | Application models, interfaces, and provider-independent contracts |
| Infrastructure | AI provider integrations, document ingestion, and chunking implementations |
| Tests | Automated validation of application and infrastructure components |

### AI Provider Architecture

```mermaid
flowchart TD
    A[Client] --> B[ASP.NET Core API]
    B --> C[IChatService]
    C --> D[OpenAIChatService]
    C --> E[AzureOpenAIChatService]
    D --> F[OpenAI API]
    E --> G[Azure OpenAI]
    G --> H[Chat Deployment]

    I[IEmbeddingService] --> J[AzureOpenAIEmbeddingService]
    J --> G
    G --> K[Embedding Deployment]
```

Chat providers are selected through application configuration and dependency injection at startup. Switching providers does not require changes to the API controller or application contracts.

### Knowledge Processing Pipeline

```mermaid
flowchart LR
    A[Markdown Documents] --> B[Document Reader]
    B --> C[Document Chunker]
    C --> D[Embedding Generation]
    D -. Planned .-> E[Vector Storage]
    E -. Planned .-> F[Semantic Retrieval]
    F -. Planned .-> G[Grounded Answer]
```

Document ingestion, chunking, and embedding generation are implemented as independently testable components. Connecting these components into an end-to-end RAG pipeline is in progress.

## Implemented Features

- Controller-based ASP.NET Core REST API.
- Direct OpenAI chat integration.
- Azure OpenAI chat integration.
- Configuration-driven chat provider selection.
- Dependency injection and provider abstractions.
- Asynchronous operations and cancellation token propagation.
- Markdown document ingestion with input validation.
- Fixed-size document chunking with configurable overlap.
- Source metadata and character offset tracking.
- Azure OpenAI embedding generation.
- Verified generation of 1,536-dimensional embedding vectors.
- Secure local credential management.
- Automated xUnit tests.
- GitHub Actions build and test pipeline.

## Azure OpenAI Deployments

The application uses separate Azure OpenAI model deployments for chat generation and embedding generation.

| Deployment | Model | Responsibility |
| --- | --- | --- |
| chat-dev | gpt-6-luna | Natural-language answer generation |
| embedding-dev | text-embedding-3-small | Numerical vector generation |

Deployment names and endpoint configuration can be customized for different Azure resources.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- OpenAI API access or an Azure OpenAI resource
- Azure OpenAI embedding deployment for embedding functionality

### Clone and Build

```bash
git clone https://github.com/edwardgnt/knowledge-operations-assistant.git
cd knowledge-operations-assistant

dotnet restore
dotnet build
```

### Configure Application Settings

AI provider selection is configured in:

```text
src/KnowledgeAssistant.Api/appsettings.json
```

Example configuration:

```json
{
  "AI": {
    "Provider": "AzureOpenAI"
  },
  "OpenAI": {
    "Model": "gpt-6-luna"
  },
  "AzureOpenAI": {
    "Endpoint": "https://YOUR-RESOURCE.openai.azure.com/",
    "DeploymentName": "chat-dev",
    "EmbeddingDeploymentName": "embedding-dev"
  }
}
```

Supported chat provider values:

- OpenAI
- AzureOpenAI

### Configure Local Secrets

API keys must never be committed to source control.

For Bash-compatible environments, API keys can be stored using .NET User Secrets without entering their values directly into shell history.

For direct OpenAI:

```bash
read -rsp "OpenAI API key: " OPENAI_KEY
echo
dotnet user-secrets set "OpenAI:ApiKey" "$OPENAI_KEY" \
  --project src/KnowledgeAssistant.Api
unset OPENAI_KEY
```

For Azure OpenAI:

```bash
read -rsp "Azure OpenAI API key: " AZURE_KEY
echo
dotnet user-secrets set "AzureOpenAI:ApiKey" "$AZURE_KEY" \
  --project src/KnowledgeAssistant.Api
unset AZURE_KEY
```

User Secrets is intended for local development. Production authentication using Microsoft Entra ID and Managed Identity is planned.

### Run the Application

```bash
dotnet run --project src/KnowledgeAssistant.Api
```

Use the listening URL displayed in the terminal.

## API Usage

### POST /api/ask

Submit a natural-language question to the configured chat provider.

```bash
curl -i -X POST http://localhost:5196/api/ask \
  -H "Content-Type: application/json" \
  -d '{"question":"What is our refund policy?"}'
```

Example response:

```json
{
  "answer": "I do not have access to your organization's refund policy."
}
```

The current endpoint provides a non-RAG chat baseline. Retrieved document context and source citations will be introduced in a later milestone.

The API is currently intended for local development and is not yet production-hardened.

## Automated Testing

The project uses xUnit to validate application behavior, input validation, exception handling, and deterministic document processing.

Current test coverage includes:

- Markdown document reading.
- Empty document validation.
- Unsupported file extensions.
- Chunk content and character offsets.
- Chunk overlap and boundary conditions.
- Invalid chunking parameters.
- Embedding input validation using a test double.

Run the test suite:

```bash
dotnet test --configuration Release
```

Automated tests do not require live OpenAI or Azure OpenAI requests.

## Continuous Integration

GitHub Actions automatically validates pull requests targeting main and pushes to main.

The CI workflow performs:

```bash
dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --no-build --configuration Release
```

External AI calls are excluded from the standard CI pipeline to maintain deterministic, cost-efficient validation.

## Development Workflow

The project follows an incremental GitHub-based development workflow:

1. Create a feature or maintenance branch.
2. Implement and validate changes locally.
3. Review staged changes.
4. Create meaningful Conventional Commits.
5. Push the branch and open a pull request.
6. Verify automated CI checks.
7. Review and merge the changes.
8. Synchronize main and clean up completed branches.

## Roadmap

- [x] .NET solution architecture
- [x] GitHub repository and CI workflow
- [x] Direct OpenAI integration
- [x] Azure OpenAI integration
- [x] Configuration-driven provider selection
- [x] Markdown document ingestion
- [x] Document chunking
- [x] Embedding generation
- [ ] Cosine similarity calculations
- [ ] Vector storage and semantic retrieval
- [ ] Retrieval-Augmented Generation (RAG)
- [ ] Grounded answers with source citations
- [ ] Azure AI Search and hybrid retrieval
- [ ] Structured operational data with EF Core
- [ ] Function and tool calling
- [ ] Controlled agent orchestration
- [ ] AI evaluation and observability
- [ ] Microsoft Entra ID and Managed Identity
- [ ] Azure application deployment

## Author

Edward Güereque

Software Engineer focused on .NET, backend engineering, cloud integrations, and AI-enabled business systems.

[GitHub Profile](https://github.com/edwardgnt)
