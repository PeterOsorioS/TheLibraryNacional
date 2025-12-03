using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLibraryNacional.Domain.Entities.Auditorias;

public class AuditoriaLibros : BaseEntity
{
    public string Accion { get; set; } = default!;
    public int ISBN { get; set; }
    public int EditorialId { get; set; }
    public string Titulo { get; set; } = default!;
    public string? Sinopsis { get; set; }
    public string? NPaginas { get; set; }
    public string? ValoresAnteriores { get; set; }
    public string? ValoresNuevos { get; set; }
}
