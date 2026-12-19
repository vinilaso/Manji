using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Domain.Patterns.Results;
using Manji.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace Manji.Infrastructure.Email
{
    internal sealed class ResendEmailService(
        HttpClient httpClient, 
        IOptions<EmailSettings> settings, 
        ILogger<ResendEmailService> logger)
        : IEmailService
    {
        private sealed record ResendErrorResponse(string Name, string Message);

        public async Task<Result> SendMessageAsync(MailMessage message, CancellationToken cancellationToken = default)
        {
            try
            {
                ResendSendPayload payload = message.MapResend(settings.Value);
                using HttpResponseMessage response = await httpClient.PostAsJsonAsync("emails", payload, cancellationToken);

                if (!response.IsSuccessStatusCode)
                    return await HandleUnsuccessfulResponse(response, cancellationToken);

                return Result.Success();
            }
            catch (Exception e)
            {
                logger.LogError(e, "Falha ao contatar a API do provedor de e-mails.");

                if (e is HttpRequestException or TaskCanceledException)
                    return Error.Failure("Email.NetworkError", "Falha de rede ao tentar contatar a API do provedor de e-mails.");

                throw;
            }
        }

        private async Task<Result> HandleUnsuccessfulResponse(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            try
            {
                ResendErrorResponse? error = await response.Content.ReadFromJsonAsync<ResendErrorResponse>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken
                );

                if (error is null)
                    return Error.Failure("Email.ProviderError", $"A API do provedor de e-mails retornou o status {response.StatusCode}.");

                return Error.Failure(error.Name, error.Message);
            }
            catch (JsonException e)
            {
                logger.LogError(e, "Erro ao deserializar a resposta da API do Resend.");
                return Error.Failure("Json.DeserializationError", "A resposta do provedor de e-mails não é um JSON válido.");
            }
        }
    }
}
