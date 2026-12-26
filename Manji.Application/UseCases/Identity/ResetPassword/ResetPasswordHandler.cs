using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Patterns.Results;
using MediatR;

namespace Manji.Application.UseCases.Identity.ResetPassword
{
    internal sealed class ResetPasswordHandler(IIdentityService identityService) : IRequestHandler<ResetPasswordCommand, Result>
    {
        public Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            return identityService.ResetPasswordAsync(request.Email, request.Token, request.Password, cancellationToken);
        }
    }
}
