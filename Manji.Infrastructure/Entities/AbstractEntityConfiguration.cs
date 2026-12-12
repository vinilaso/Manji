using Manji.Domain.Extensions.System;
using Manji.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Manji.Infrastructure.Entities
{
    internal abstract class AbstractEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : class
    {
        internal abstract Module Module { get; }
        internal abstract string TableName { get; }

        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.ToTable(BuildTableName());
            ConfigureEntity(builder);
        }

        private string BuildTableName()
        {
            return $"{Module.Name}_{TableName.ToSnakeCaseUpper()}";
        }

        protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
    }
}
