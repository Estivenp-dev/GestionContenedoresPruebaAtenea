using SeguimientoContenedores.Domain.Entidades;
using SeguimientoContenedores.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Application.Servicios
{
    public interface ISubProcesoContenedorServicio
    {
        // Obtener los subprocesos asociados a un contenedor y paso específico
        Task<List<SubProcesosContenedor>> ObtenerDelPasoAsync(
        Guid contenedorId,
        PasosContenedores paso);

        // Registrar un nuevo subproceso para un contenedor
        Task RegistrarAsync(
            Guid contenedorId,
            PasosContenedores paso,
            string nombre,
            bool? valorCheck,
            DateTime? fecha,
            string? rutaArchivo);



    }
}
