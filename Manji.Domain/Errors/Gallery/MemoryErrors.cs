using Manji.Domain.Entities.Gallery;
using Manji.Domain.Patterns.Results;

namespace Manji.Domain.Errors.Gallery
{
    public static class MemoryErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Memory.NotFound",
            "Não foi encontrada uma memória com o ID informado nesta coleção."
        );

        public static readonly Error CaptionTooLong = Error.Validation(
            "Memory.CaptionTooLong",
            $"A legenda pode ter no máximo {Memory.MaxCaptionLength} caracteres."
        );

        public static readonly Error AmbiguousTrack = Error.Validation(
            "Memory.AmbiguousTrack",
            "Informe só uma música: uma já cadastrada no Manji ou uma do Deezer."
        );

        public static readonly Error NotOwner = Error.Forbidden(
            "Memory.NotOwner",
            "Esta ação é permitida somente para o usuário que criou esta memória."
        );
    }
}