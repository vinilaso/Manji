using Manji.Application.Abstractions.Files;
using Manji.Domain.Entities.Files;
using System.Text;

namespace Manji.Infrastructure.Services.Files
{
    internal sealed class SignatureFileTypeDetector : IFileTypeDetector
    {
        private static readonly DetectedFileType Jpeg = new(FileKind.Photo, "image/jpeg", ".jpg");
        private static readonly DetectedFileType Png = new(FileKind.Photo, "image/png", ".png");
        private static readonly DetectedFileType WebP = new(FileKind.Photo, "image/webp", ".webp");
        private static readonly DetectedFileType Heic = new(FileKind.Photo, "image/heic", ".heic");
        private static readonly DetectedFileType Mp4 = new(FileKind.Video, "video/mp4", ".mp4");
        private static readonly DetectedFileType QuickTime = new(FileKind.Video, "video/quicktime", ".mov");
        private static readonly DetectedFileType WebM = new(FileKind.Video, "video/webm", ".webm");

        private static readonly HashSet<string> HeicBrands = ["heic", "heix", "hevc", "hevx", "mif1", "msf1"];
        private static readonly HashSet<string> Mp4Brands = ["isom", "iso2", "iso4", "iso5", "iso6", "mp41", "mp42", "avc1", "M4V ", "dash"];

        public int HeaderLength => 32;

        public DetectedFileType? Detect(ReadOnlySpan<byte> header)
        {
            if (header.StartsWith((byte[])[0xFF, 0xD8, 0xFF]))
                return Jpeg;

            if (header.StartsWith((byte[])[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
                return Png;

            if (header.Length >= 12 && Ascii(header[..4]) == "RIFF" && Ascii(header[8..12]) == "WEBP")
                return WebP;

            if (header.StartsWith((byte[])[0x1A, 0x45, 0xDF, 0xA3]))
                return WebM;

            if (header.Length >= 12 && Ascii(header[4..8]) == "ftyp")
                return DetectIsoMedia(Ascii(header[8..12]));

            return null;
        }

        private static DetectedFileType? DetectIsoMedia(string brand)
        {
            if (HeicBrands.Contains(brand))
                return Heic;

            if (brand == "qt  ")
                return QuickTime;

            if (Mp4Brands.Contains(brand) || brand.StartsWith("3gp", StringComparison.Ordinal))
                return Mp4;

            return null;
        }

        private static string Ascii(ReadOnlySpan<byte> bytes) => Encoding.ASCII.GetString(bytes);
    }
}
