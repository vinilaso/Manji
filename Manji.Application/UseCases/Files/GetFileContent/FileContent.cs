namespace Manji.Application.UseCases.Files.GetFileContent
{
    /// <summary>
    /// Conteúdo de um arquivo pronto para ser entregue. Quem recebe é responsável por fechar o fluxo.
    /// </summary>
    public sealed record FileContent(Stream Content, string ContentType, string Sha256, DateTimeOffset LastModified);
}