namespace Manji.Application.Abstractions.Email.Templates
{
    public interface IMailTemplate<T> where T : class
    {
        string ID { get; }
    }
}
