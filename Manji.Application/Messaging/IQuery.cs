using MediatR;

namespace Manji.Application.Messaging
{
    public interface IQuery<T> : IRequest<T>;
}
