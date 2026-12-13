using MediatR;

namespace Manji.Application.Messaging
{
    public interface ICommand : IRequest;
    public interface ICommand<T> : IRequest<T>;
}
