using Manji.Domain.Extensions.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Manji.Infrastructure.Extensions.Microsoft.EntityFrameworkCore
{
    internal static class ModelBuilderExtensions
    {
        internal static void ApplySnakeCaseUpperConvention(this ModelBuilder builder)
        {
            foreach (IMutableEntityType? entity in builder.Model.GetEntityTypes())
            {
                foreach (IMutableProperty? property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToSnakeCaseUpper());
                }
            }
        }
    }
}
