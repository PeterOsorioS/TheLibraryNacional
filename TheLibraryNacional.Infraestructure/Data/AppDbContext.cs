using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Domain.Entities.Auditorias;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Persistence.Data.TablesConfigurations.Autores;
using TheLibraryNacional.Persistence.Data.TablesConfigurations.Editoriales;
using TheLibraryNacional.Persistence.Data.TablesConfigurations.Libros;

namespace TheLibraryNacional.Persistence.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    #region Libros
    public DbSet<Libro> Libros { get; set; }
    #endregion

    #region Autores
    public DbSet<Autor> Autores { get; set; }
    public DbSet<AutorLibro> AutoresLibros { get; set; }
    #endregion

    #region Editoriales
    public DbSet<Editorial> Editoriales { get; set; }
    #endregion

    #region Auditorias
    public DbSet<AuditoriaLibros> Auditorias { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Autores
        modelBuilder.ApplyConfiguration(new AutorConfig());
        modelBuilder.ApplyConfiguration(new AutorLibroConfig());
        #endregion

        #region Editoriales
        modelBuilder.ApplyConfiguration(new EditorialConfig());
        #endregion

        #region Libros
        modelBuilder.ApplyConfiguration(new LibroConfig());
        #endregion

        base.OnModelCreating(modelBuilder);
    }
}
