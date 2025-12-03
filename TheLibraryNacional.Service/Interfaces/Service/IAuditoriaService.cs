using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Auditorias;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface IAuditoriaService
{
    public Task<Result<string>> CrearAuditoria(AuditoriaLibros auditoria);

}
