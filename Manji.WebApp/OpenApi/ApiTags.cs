namespace Manji.WebApp.OpenApi
{
    internal static class ApiTags
    {
        internal const string Health = nameof(Health);
        internal const string Identity = nameof(Identity);
        internal const string Admin = nameof(Admin);
        internal const string Music = nameof(Music);
        internal const string Gallery = nameof(Gallery);
        internal const string Groups = nameof(Groups);
        internal const string Files = nameof(Files);

        internal static readonly IReadOnlyList<(string Name, string Description)> All =
        [
            (Health,
                "Verificação de saúde do aplicativo."),

            (Identity,
                "Solicitação de acesso e login do usuário."),

            (Admin,
                "Operações realizadas somente pelos administradores do sistema."),

            (Music,
                "Preferências e catálogo musical do usuário."),

            (Gallery,
                "Coleções da galeria de fotos e vídeos."),

            (Groups,
                "Grupos de pessoas que compartilham coleções. Cada coleção pertence a um grupo, e só os membros dele a veem."),

            (Files,
                "Envio e consulta de fotos e vídeos.")
        ];
    }
}
