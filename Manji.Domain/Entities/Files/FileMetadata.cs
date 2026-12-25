namespace Manji.Domain.Entities.Files
{
    public sealed record FileMetadata(int? Width, int? Heigth, double? DurationInSeconds, bool? HasAudio)
    {
        public static readonly FileMetadata Empty = new(null, null, null, null);
    }
}
