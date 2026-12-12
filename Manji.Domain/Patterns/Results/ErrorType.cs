namespace Manji.Domain.Patterns.Results
{
    public enum ErrorType
    {
        Failure,
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        External
    }
}
