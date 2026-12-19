namespace Manji.Application.Exceptions.Email
{
    public sealed class InvalidEmailException(string property, string message) : Exception(message)
    {
        public string Property { get; } = property;
    }
}
