using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Domain.Patterns.Results;

namespace Manji.WebApp.HostedServices.Email
{
    internal sealed class EmailBackgroundService(
        IEmailQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<EmailBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Serviço de fila de e-mails iniciado.");

            await foreach (MailMessage message in queue.DequeueAsync(stoppingToken))
            {
                try
                {
                    using IServiceScope scope = scopeFactory.CreateScope();
                    IEmailService service = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    Result result = await service.SendMessageAsync(message, stoppingToken);

                    if (result.IsFailure)
                    {
                        logger.LogError("Falha ao enviar o e-mail \"{Subject}\" para {To}: {Code} - {Message}",
                            message.Subject, ConcatRecipients(message), result.Error.Code, result.Error.Message);
                    }
                }
                catch (Exception e)
                {
                    logger.LogError(e, "Falha ao enviar e-mail para {To}", ConcatRecipients(message));
                }
            }
        }

        private static string ConcatRecipients(MailMessage message)
        {
            return string.Join(", ", message.To.Select(to => to.Email));
        }
    }
}
