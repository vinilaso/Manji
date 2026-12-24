namespace Manji.Domain.Abstractions.Music.Services
{
    /// <summary>
    /// Música como veio do catálogo externo, antes de ser gravada no catálogo do Manji.
    /// </summary>
    public sealed record CatalogTrack(
        string ExternalId,
        string Title,
        string Url,
        int DurationInSeconds,
        string? PreviewUrl,
        CatalogArtist Artist,
        CatalogAlbum? Album
    )
    {
        public bool HasPreview => !string.IsNullOrWhiteSpace(PreviewUrl);
    }

    public sealed record CatalogArtist(string ExternalId, string Name, string? PictureUrl);

    public sealed record CatalogAlbum(string ExternalId, string Title, string? PictureUrl);
}
