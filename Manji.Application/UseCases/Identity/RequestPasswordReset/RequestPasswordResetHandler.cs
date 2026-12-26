using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Email.DTOs;
using Manji.Application.Abstractions.Email.Templates.ResetPassword;
using Manji.Application.Abstractions.Links;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Entities.Identity;
using Manji.Domain.Errors.Identity;
using Manji.Domain.Patterns.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Manji.Application.UseCases.Identity.RequestPasswordReset
{
    internal sealed class RequestPasswordResetHandler(
        IAppLinkGenerator linkGenerator,
        IUserRepository userRepository,
        IIdentityService identityService,
        IEmailQueue emailQueue,
        ILogger<RequestPasswordResetHandler> logger) : IRequestHandler<RequestPasswordResetCommand, Result>
    {
        public async Task<Result> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
        {
            Result<string> token = await identityService.GeneratePasswordResetTokenAsync(request.Email);

            if (token.IsFailure)
                LogError(token.Error, request.Email);
            else
                await SendResetPasswordEmailAsync(token.Value, request.Email, cancellationToken);

            return token;
        }

        private void LogError(Error error, string email)
        {
            logger.LogError(
                "Ocorreu um erro ao gerar o token de redefinição de senha para o e-mail {Email}: {Code} - {Message}",
                email, error.Code, error.Message
            );
        }

        private async Task SendResetPasswordEmailAsync(string token, string email, CancellationToken cancellationToken)
        {
            User? user = await userRepository.FindByEmailAsync(email, cancellationToken);

            if (user is null)
            {
                LogError(UserErrors.NotFoundByEmail, email);
                return;
            }

            ResetPasswordMailVariables variables = new(
                Name: user.FullName,
                Link: linkGenerator.ResetPasswordPage(user.Email ?? email, token)
            );

            MailMessage message = new MailMessageBuilder()
                .AddRecipient(email, user.FullName)
                .AddSubject("Solicitação de redefinição de senha.")
                .AddTemplate(ResetPasswordMailTemplate.Instance)
                .WithVariables(variables)
                .Build();

            await emailQueue.EnqueueAsync(message, cancellationToken);
        }
    }
}
