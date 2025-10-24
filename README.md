# MVP Conf - Azure OpenAI Chat

Aplicação de chat usando Azure OpenAI Service com GPT-4.

## Requisitos

- .NET 8.0 SDK ou superior
- Conta Azure com Azure OpenAI Service configurado

## Instalação

1. Clone o repositório
2. Instale as dependências:
```bash
dotnet restore
```

## Configuração

1. Configure as variáveis de ambiente:
```bash
setx AZURE_OPENAI_ENDPOINT "seu-endpoint-aqui"
setx AZURE_OPENAI_API_KEY "sua-chave-aqui"
```

2. Instale as dependências:
```bash
dotnet restore
```

3. Execute:
```bash
dotnet run
```

## Como Usar

```bash
dotnet run
```

## Dependências

- **Azure.AI.OpenAI** (2.1.0) - SDK oficial do Azure OpenAI
- **Azure.Identity** (1.13.0) - Autenticação do Azure

## Personalização

Você pode ajustar a personalidade da IA no `Program.cs`:

```csharp
var gpt = new GPT4(
    temperature: 0.7f,  // 0.0-2.0 (criatividade)
   `` systemPrompt: "Você é um assistente amigável..."
);
```