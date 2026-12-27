namespace Manji.Domain.Abstractions.Gallery.DTOs
{
    public sealed record CollectionScope(Guid CollectionId, Guid? GroupId, Guid CreatedById);
}
