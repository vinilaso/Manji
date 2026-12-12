using System.Text.RegularExpressions;

namespace Manji.Domain.Extensions.System
{
    public static partial class StringExtensions
    {
        public static string ToSnakeCaseUpper(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            string snakeCase = CamelToSnakeCase().Replace(str, "$1_$2");
            return snakeCase.ToUpperInvariant();
        }

        [GeneratedRegex(@"([a-z0-9])([A-Z])", RegexOptions.Compiled)]
        private static partial Regex CamelToSnakeCase();
    }
}
