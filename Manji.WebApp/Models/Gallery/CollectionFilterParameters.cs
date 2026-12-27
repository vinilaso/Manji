using Manji.Domain.Abstractions.Gallery.DTOs;
using Manji.Domain.Abstractions.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace Manji.WebApp.Models.Gallery
{
    /// <summary>
    /// Filtros da busca de coleções.
    /// </summary>
    /// <param name="Text">Texto procurado no nome e na descrição da coleção.</param>
    /// <param name="GroupId">Só as coleções deste grupo. Um grupo do qual você não participa devolve a lista vazia.</param>
    /// <param name="From">Primeiro dia de criação, no formato yyyy-MM-dd, no fuso de São Paulo.</param>
    /// <param name="To">Último dia de criação (incluído), no formato yyyy-MM-dd, no fuso de São Paulo.</param>
    /// <param name="Order">Ordem pela data de criação. Padrão: das mais recentes para as mais antigas.</param>
    public readonly record struct CollectionFilterParameters(
        [FromQuery] string? Text,
        [FromQuery] Guid? GroupId,
        [FromQuery] DateOnly? From,
        [FromQuery] DateOnly? To,
        [FromQuery] SortDirection? Order
    )
    {
        public CollectionFilter ToFilter()
        {
            return new CollectionFilter
            {
                Text = string.IsNullOrWhiteSpace(Text) ? null : Text.Trim(),
                GroupId = GroupId,
                From = From,
                To = To,
                Order = Order ?? SortDirection.Descending
            };
        }
    }
}
