using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLibraryNacional.Domain.Entities;

public abstract class BaseEntity
{
    public long Id { get; set; }
    public DateTime FechaAdicion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public long idUsuarioAdicion { get; set; }
}
