using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheLibraryNacional.Domain.Entities.Autores;

namespace TheLibraryNacional.Persistence.Data.TablesConfigurations.Autores;

public class AutorConfig : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("autores");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre)
               .HasMaxLength(45)
               .IsRequired();

        builder.Property(x => x.Apellidos)
               .HasMaxLength(45)
               .IsRequired();

        builder.HasMany(x => x.AutoresLibros)
               .WithOne(x => x.Autor)
               .HasForeignKey(x => x.Autores_Id);

        ConfigureColumns(builder);

        builder.HasIndex(x => x.Nombre);

        builder.HasIndex(x => x.Apellidos);
    }
    private void ConfigureColumns(EntityTypeBuilder<Autor> builder)
    {
        builder.Property(x => x.Id)
               .HasColumnName("id");

        builder.Property(x => x.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(45)
               .IsRequired();

        builder.Property(x => x.Apellidos)
               .HasColumnName("apellidos")
               .HasMaxLength(45)
               .IsRequired();
    }

}
