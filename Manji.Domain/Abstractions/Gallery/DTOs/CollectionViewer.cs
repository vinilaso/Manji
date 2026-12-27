namespace Manji.Domain.Abstractions.Gallery.DTOs
{
    public sealed record CollectionViewer(Guid UserId, bool IsAdmin);
}
