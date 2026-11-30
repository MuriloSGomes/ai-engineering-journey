# Estudos de Engenharia de IA Aplicada

Repositório do plano autodidata de 48 semanas. Cada fase adiciona uma capacidade ao projeto âncora.

## Rodando o ambiente local

1. Banco com pgvector: `docker compose up -d`
2. Modelos locais: `ollama pull llama3.2:3b` e `ollama pull nomic-embed-text`
3. Console de teste:
   ```bash
   cd src/HelloLLM
   dotnet add package Microsoft.Extensions.AI
   dotnet add package OllamaSharp
   dotnet run
   ```

## Progresso

| Fase | Tema | Status |
| --- | --- | --- |
| 0 | Setup e diagnóstico | em andamento |
| 1 | Fundamentos de IA (M1) | |
| 2 | APIs, prompts e RAG (M1, M2) | |
| 3 | MCP (M3) | |
| 4 | Agentes e arquitetura (M4, M8) | |
| 5 | DevOps e AIOps (M6) | |
| 6 | Fine-tuning e avaliação (M9) | |
| 7 | Governança, UX, PM (M5, M7, M10) | |
| 8 | Capstone e carreira (M11, M12) | |

Diário de estudo: [LEARNING_LOG.md](LEARNING_LOG.md)
