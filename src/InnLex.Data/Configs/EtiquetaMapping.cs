using InnLex.Data.Converters;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class EtiquetaMapping : EntityMapping<Etiqueta>
    {
        public override void Configure(EntityTypeBuilder<Etiqueta> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.Property(x => x.Cor).HasColumnType("varchar(7)");

            var converter = new EnumCollectionJsonValueConverter<Recurso>();
            var comparer = new CollectionValueComparer<Recurso>();

            builder.Property(x => x.Recursos)
                .HasConversion(converter!)
                .Metadata.SetValueComparer(comparer);

            builder.HasMany(x => x.Casos).WithMany(x => x.CasoEtiquetas);
        }
    }
}
