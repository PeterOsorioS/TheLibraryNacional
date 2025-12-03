using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheLibraryNacional.Domain.Entities.Libros;

namespace TheLibraryNacional.Persistence.Data.TablesConfigurations.Libros;

public class LibroConfig : IEntityTypeConfiguration<Libro>
{
    public void Configure(EntityTypeBuilder<Libro> builder)
    {
        builder.ToTable("libros");

        builder.HasKey(e => e.ISBN);

        builder.Property(e => e.ISBN)
              .ValueGeneratedNever();

        builder.HasOne(x => x.Editorial)
          .WithMany(x => x.Libros)
          .HasForeignKey(x => x.Editoriales_Id);

        builder.HasMany(x => x.AutoresLibros)
            .WithOne(x => x.Libro)
            .HasForeignKey(x => x.Libros_ISBN);

        ConfigureColumns(builder);

        builder.HasIndex(x => x.Titulo);

        builder.HasIndex(x => new { x.Editoriales_Id, x.Titulo });
    }

    private void ConfigureColumns(EntityTypeBuilder<Libro> builder)
    {
      
        builder.Property(x => x.Editoriales_Id)
            .HasColumnName("editoriales_id")
            .IsRequired();

        builder.Property(x => x.Titulo)
            .HasColumnName("titulo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Sinopsis)
            .HasColumnName("sinopsis")
            .HasMaxLength(500);

        builder.Property(x => x.N_Paginas)
            .HasColumnName("n_paginas")
            .HasMaxLength(10);
    }
}