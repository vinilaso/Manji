using Manji.Domain.Entities.Files;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Files
{
    public static class StoredFileErrors
    {
        public static readonly Error StoragePathRequired = Error.Validation(
            "StoredFile.StoragePathRequired",
            "É necessário informar o caminho onde o arquivo foi armazenado."
        );

        public static readonly Error ContentTypeRequired = Error.Validation(
            "StoredFile.ContentTypeRequired",
            "É necessário informar o tipo de conteúdo do arquivo (por exemplo, image/jpeg ou video/mp4)."
        );

        public static readonly Error Sha256Required = Error.Validation(
            "StoredFile.Sha256Required",
            "É necessário informar o hash SHA-256 do conteúdo do arquivo."
        );

        public static readonly Error NonPositiveSize = Error.Validation(
            "StoredFile.NonPositiveSize",
            "O tamanho do arquivo precisa ser maior que zero."
        );

        public static readonly Error NotOwner = Error.Forbidden(
            "StoredFile.NotOwner",
            "Só quem enviou o arquivo pode usá-lo."
        );

        public static Error UnexpectedKind(FileKind expected) => Error.Validation(
            "StoredFile.UnexpectedKind", 
            $"Era esperado um arquivo do tipo {expected}."
        );

        public static readonly Error AlreadyAttached = Error.Conflict(
            "StoredFile.AlreadyAttached", 
            "Este arquivo já está em uso."
        );
        public static readonly Error NotFound = Error.NotFound(
            "StoredFile.NotFound",
            "Não foi encontrado o arquivo informado."
        );

        public static readonly Error Empty = Error.Validation(
            "StoredFile.Empty",
            "O arquivo enviado está vazio."
        );

        public static readonly Error UnsupportedFormat = Error.Validation(
            "StoredFile.UnsupportedFormat",
            "O formato do arquivo não é aceito. Envie fotos JPEG, PNG, WebP ou HEIC, ou vídeos MP4, MOV ou WebM."
        );

        public static Error TooLarge(long maxSizeInBytes) => Error.Validation(
            "StoredFile.TooLarge",
            $"O arquivo passa do limite de {maxSizeInBytes / (1024 * 1024)} MB."
        );

    }
}
