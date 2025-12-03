using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheLibraryNacional.Domain.Entities.Autores;

namespace TheLibraryNacional.Persistence.Data.TablesConfigurations.Autores;

public class AutorLibroConfig : IEntityTypeConfiguration<AutorLibro>
{
    public void Configure(EntityTypeBuilder<AutorLibro> builder)
    {
        builder.ToTable("autores_has_libros");

        builder.HasKey(x => new { x.Autores_Id, x.Libros_ISBN });

        builder.HasOne(x => x.Autor)
               .WithMany(x => x.AutoresLibros)
               .HasForeignKey(x => x.Autores_Id);

        builder.HasOne(x => x.Libro)
               .WithMany(x => x.AutoresLibros)
               .HasForeignKey(x => x.Libros_ISBN);

        ConfigureColumns(builder);

        builder.HasIndex(x => x.Autores_Id);

        builder.HasIndex(x => x.Libros_ISBN);
    }

    private void ConfigureColumns(EntityTypeBuilder<AutorLibro> builder)
    {
        builder.Property(x => x.Autores_Id)
               .HasColumnName("autores_id");
    }
}