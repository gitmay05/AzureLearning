# AzureLearningAPI — README

Brief: This solution demonstrates several Azure services wired together in a small learning project. It is intended for local development, demos, and interview explanation.

Projects
- AzureLearningAPI (Web API)
  - ServiceBusSenderService: sends messages to Azure Service Bus (ServiceBus:ServiceBusConnectionString)
  - BlobService: uploads images to Azure Blob Storage (AzureBlob:ConnectionString, AzureBlob:ContainerName)
  - KeyVaultTestController: reads configuration values (Key Vault values override appsettings when configured)
  - Uses Application Insights and Swagger

- Microservice2 (Web API / Host)
  - ServiceBusReceiverService: BackgroundService using ServiceBusProcessor to receive messages from the queue

- ReduceImage and imagereduce (Azure Functions projects)
  - BlobTrigger functions that react to blob events

Azure services used
- Azure Service Bus — messaging (send + background receiver)
- Azure Blob Storage — store images and trigger functions
- Azure Key Vault — secure secret storage and configuration provider
- Application Insights — telemetry
- Azure Functions — serverless blob-trigger functions

Key files
- Program.cs (AzureLearningAPI) — registers Key Vault provider using DefaultAzureCredential
- appsettings.json — local fallback configuration keys
- Controllers/KeyVaultTestController.cs — example endpoint that reads configuration
- ServiceBusSenderService.cs — sends messages
- Service/BlobService.cs — uploads blobs
- Microservice2/ServiceBusReceiverService.cs — background receiver

Prerequisites
- .NET 8 SDK
- Azure CLI (for interacting with Key Vault and resources)
- Optional: Visual Studio or VS Code for debugging

Run locally (Visual Studio)
1. Open solution AzureLearningAPI.sln in Visual Studio.
2. Set AzureLearningAPI as the startup project and run (or run multiple projects: AzureLearningAPI and Microservice2).
3. Open Swagger at https://localhost:{port}/swagger to explore endpoints.

Run locally (dotnet CLI)
1. Build solution: `dotnet build AzureLearningAPI.sln`
2. Run API: `cd AzureLearningAPI && dotnet run`
3. Run Microservice2 in a separate terminal: `cd Microservice2 && dotnet run`

Key Vault setup (CLI examples)
- Add secrets to Key Vault using secret names that map to configuration keys using `--` between sections.
  - Example: Service Bus
	`az keyvault secret set --vault-name <vault-name> --name "ServiceBus--ServiceBusConnectionString" --value "<your-connection-string>"`
  - Blob Storage
	`az keyvault secret set --vault-name <vault-name> --name "AzureBlob--ConnectionString" --value "<your-blob-connstr>"`
  - API key
	`az keyvault secret set --vault-name <vault-name> --name "ApiKeys--Dummy" --value "<your-api-key>"`

- Ensure the application has permission to read secrets:
  - For development: sign in with `az login` and use Visual Studio credentials (DefaultAzureCredential picks these up).
  - For Azure hosts: assign a Managed Identity to the host and grant it `get` secret permission:
	`az keyvault set-policy --name <vault-name> --object-id <principal-object-id> --secret-permissions get list`

How configuration mapping works
- The Key Vault configuration provider merges Key Vault secrets into IConfiguration. Secret names with `--` map to configuration sections (e.g., `ServiceBus--ServiceBusConnectionString` -> `ServiceBus:ServiceBusConnectionString`).

Test endpoints
- Read masked secrets: GET /api/KeyVaultTest/secrets
  - Returns masked connection strings (first 4 and last 4 chars) and ApiKeys:Dummy value (useful to confirm override)

Quick 90-second demo script (memorize)
1. Explain architecture: web API sends messages, background service receives them, blobs store images and functions react to blobs, Key Vault stores secrets.
2. Show code: open ServiceBusSenderService (show SendMessageAsync), open Microservice2 ServiceBusReceiverService (show MessageHandler).
3. Show configuration: open appsettings.json and Program.cs to explain AddAzureKeyVault and DefaultAzureCredential.
4. Run the app, call POST that triggers ServiceBus message (or run SendMessageAsync), show Microservice2 console logging the received message.
5. Show /api/KeyVaultTest/secrets to prove configuration values are available (masked).

Security notes
- Never commit production secrets. Use Key Vault + Managed Identity in production.
- Do not expose raw secrets in controller responses; the provided controller masks values.

Useful commands
- Build: `dotnet build`
- Run API: `dotnet run --project AzureLearningAPI`
- Run receiver: `dotnet run --project Microservice2`
- Add Key Vault secret: see examples above

If you want, I can add a README section that includes exact commands to provision Service Bus, Storage Account, and Key Vault in Azure CLI and role assignment steps.
