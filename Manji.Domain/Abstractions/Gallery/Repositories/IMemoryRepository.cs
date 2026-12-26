using Manji.Domain.Abstractions.Database;
using Manji.Domain.Entities.Gallery;

namespace Manji.Domain.Abstractions.Gallery.Repositories
{
    public interface IMemoryRepository : IRepository<Memory>
    {
        /// <summary>
        /// Busca a memória da coleção informada, com o arquivo e a música (artista e álbum) carregados.
        /// </summary>
        Task<Memory?> FindWithDetailsAsync(Guid collectionId, Guid id, CancellationToken cancellationToken = default);
    }
}
