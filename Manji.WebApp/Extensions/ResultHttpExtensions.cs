using Manji.Domain.Patterns.Results;

namespace Manji.WebApp.Extensions
{
    internal static class ResultHttpExtensions
    {
        internal static IResult ToHttpResult(this Result result, Func<IResult> onSuccess)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(onSuccess);

            return result.IsSuccess ? onSuccess() : result.Error.CreateProblemDetails();
        }

        internal static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(onSuccess);

            return result.IsSuccess ? onSuccess(result.Value) : result.Error.CreateProblemDetails();
        }

        internal static IResult CreateProblemDetails(this Error error)
        {
            return TypedResults.Problem(
                statusCode: error.GetStatusCode(),
                title: "A domain error occurred",
                type: error.Code,
                detail: error.Message
            );
        }

        private static int GetStatusCode(this Error error)
        {
            return error.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.External => StatusCodes.Status502BadGateway,
                _ => StatusCodes.Status400BadRequest
            };
        }
    }
}
