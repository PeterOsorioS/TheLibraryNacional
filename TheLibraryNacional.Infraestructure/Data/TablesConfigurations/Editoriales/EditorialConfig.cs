using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheLibraryNacional.Domain.Entities.Editoriales;

namespace TheLibraryNacional.Persistence.Data.TablesConfigurations.Editoriales;

public class EditorialConfig : IEntityTypeConfiguration<Editorial>
{
    public void Configure(EntityTypeBuilder<Editorial> builder)
    {
        builder.ToTable("editoriales");

        builder.HasMany(x => x.Libros)
           .WithOne(x => x.Editorial)
           .HasForeignKey(x => x.Editoriales_Id);

        ConfigureColumns(builder);
        
        builder.HasIndex(x => x.Nombre);
    }

    private void ConfigureColumns(EntityTypeBuilder<Editorial> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Sede)
            .HasColumnName("sede")
            .HasMaxLength(100)
            .IsRequired();
    }
}