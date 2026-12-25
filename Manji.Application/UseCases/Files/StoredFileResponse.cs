using Manji.Domain.Entities.Files;

namespace Manji.Application.UseCases.Files
{
    /// <summary>
    /// Arquivo enviado ao Manji.
    /// </summary>
    /// <param name="Id">ID do arquivo. Use-o para vincular o arquivo a uma memória ou outra funcionalidade.</param>
    /// <param name="Kind">Tipo do arquivo: foto ou vídeo.</param>
    /// <param name="OriginalFileName">Nome do arquivo como foi enviado.</param>
    /// <param name="ContentType">Tipo de conteúdo (MIME) do arquivo.</param>
    /// <param name="SizeInBytes">Tamanho do arquivo, em bytes.</param>
    /// <param name="Width">Largura, em pixels. Vazio quando não foi identificada.</param>
    /// <param name="Height">Altura, em pixels. Vazio quando não foi identificada.</param>
    /// <param name="DurationInSeconds">Duração do vídeo, em segundos. Vazio para fotos ou quando não foi identificada.</param>
    /// <param name="HasAudio">Indica se o vídeo tem áudio. Vazio para fotos ou quando não foi identificado.</param>
    /// <param name="Status">Situação do arquivo: temporário (ainda não usado) ou em uso.</param>
    /// <param name="UploadedAt">Data e hora (UTC) do envio.</param>
    /// <param name="Url">Endereço para baixar ou exibir o arquivo.</param>
    public sealed record StoredFileResponse(
        Guid Id,
        FileKind Kind,
        string OriginalFileName,
        string ContentType,
        long SizeInBytes,
        int? Width,
        int? Height,
        double? DurationInSeconds,
        bool? HasAudio,
        FileStatus Status,
        DateTimeOffset UploadedAt,
        string Url)
    {
        public static StoredFileResponse From(StoredFile file)
        {
            ArgumentNullException.ThrowIfNull(file);

            return new StoredFileResponse(
                Id: file.Id,
                Kind: file.Kind,
                OriginalFileName: file.OriginalFileName,
                ContentType: file.ContentType,
                SizeInBytes: file.SizeInBytes,
                Width: file.Width,
                Height: file.Height,
                DurationInSeconds: file.DurationInSeconds,
                HasAudio: file.HasAudio,
                Status: file.Status,
                UploadedAt: file.UploadedAt,
                Url: $"/files/{file.Id}");
        }
    }
}