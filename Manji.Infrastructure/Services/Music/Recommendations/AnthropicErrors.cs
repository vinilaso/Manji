using Manji.Domain.Patterns.Results;

namespace Manji.Infrastructure.Services.Music.Recommendations
{
    internal static class AnthropicErrors
    {
        internal static readonly Error Unauthorized = Error.External("Anthropic.Unauthorized", "A chave de API da Anthropic é inválida. Avise o administrador do sistema.");
        internal static readonly Error RateLimited = Error.External("Anthropic.RateLimited", "O limite de requisições à Anthropic foi atingido.");
        internal static readonly Error Overloaded = Error.External("Anthropic.Overloaded", "A Anthropic está sobrecarregada no momento.");
        internal static readonly Error Unavailable = Error.External("Anthropic.Unavailable", "A API da Anthropic está indisponível.");
        internal static readonly Error InvalidRequest = Error.External("Anthropic.InvalidRequest", "A Anthropic recusou a requisição. Veja o log para o motivo.");
        internal static readonly Error NetworkError = Error.External("Anthropic.NetworkError", "Falha de rede ao contatar a Anthropic.");
        internal static readonly Error Timeout = Error.External("Anthropic.Timeout", "A Anthropic demorou demais para responder.");
        internal static readonly Error InvalidResponse = Error.External("Anthropic.InvalidResponse", "A resposta da Anthropic não é um JSON válido.");
        internal static readonly Error EmptyResponse = Error.External("Anthropic.EmptyResponse", "A IA não devolveu nenhuma sugestão.");
        internal static readonly Error Truncated = Error.External("Anthropic.Truncated", "A resposta da IA foi cortada antes do fim.");
        internal static readonly Error Refused = Error.External("Anthropic.Refused", "A IA se recusou a responder.");
        internal static readonly Error InvalidSuggestions = Error.External("Anthropic.InvalidSuggestions", "A IA respondeu fora do formato esperado.");
        internal static readonly Error NoValidSuggestions = Error.External("Anthropic.NoValidSuggestions", "A IA não sugeriu nenhuma música nova.");
    }
}
