namespace Manji.WebApp.OpenApi
{
    internal static class ApiTags
    {
        internal const string Health = nameof(Health);
        internal const string Identity = nameof(Identity);

        internal static readonly IReadOnlyList<(string Name, string Description)> All =
        [
            (Health,
                "Verificação de saúde do aplicativo."),

            (Identity,
                "Solicitação de acesso e login do usuário.")
        ];
    }
}
