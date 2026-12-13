namespace Manji.WebApp.OpenApi
{
    internal static class ApiTags
    {
        internal const string Health = nameof(Health);

        internal static readonly IReadOnlyList<(string Name, string Description)> All =
        [
            (Health,
                "Verificação de saúde do aplicativo.")
        ];
    }
}
