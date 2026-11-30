using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.AI;
using OllamaSharp;

// Ajuste para o modelo que você baixou com "ollama pull"
const string ChatModel = "llama3.2:3b";
const string EmbeddingModel = "nomic-embed-text";
var endpoint = new Uri("http://localhost:11434");

IChatClient chat = new OllamaApiClient(endpoint, ChatModel);
IEmbeddingGenerator<string, Embedding<float>> embedder = new OllamaApiClient(endpoint, EmbeddingModel);

// 1) Teste de embedding: confirma que o modelo de embeddings responde
var vetor = await embedder.GenerateVectorAsync("search_document: Olá, mundo da IA");
Console.WriteLine($"Embedding OK: {vetor.Length} dimensões\n");

// 2) Chat com histórico e streaming
var historico = new List<ChatMessage>
{
    new(ChatRole.System,
        "Você é um tutor de engenharia de IA. Responda em português, de forma curta e com exemplos em C#.")
};

Console.WriteLine($"Chat com {ChatModel}. Digite 'sair' para encerrar.");
while (true)
{
    Console.Write("\nVocê: ");
    var entrada = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(entrada) || entrada.Trim().Equals("sair", StringComparison.OrdinalIgnoreCase))
        break;

    historico.Add(new ChatMessage(ChatRole.User, entrada));

    var resposta = new StringBuilder();
    var cronometro = Stopwatch.StartNew();
    Console.Write("Tutor: ");
    await foreach (var parte in chat.GetStreamingResponseAsync(historico))
    {
        Console.Write(parte.Text);
        resposta.Append(parte.Text);
    }
    cronometro.Stop();

    historico.Add(new ChatMessage(ChatRole.Assistant, resposta.ToString()));
    Console.WriteLine($"\n[{cronometro.ElapsedMilliseconds} ms]");
}
