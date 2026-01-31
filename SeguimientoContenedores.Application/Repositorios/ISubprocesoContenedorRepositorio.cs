using SeguimientoContenedores.Domain.Entidades;
using SeguimientoContenedores.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Application.Repositorios
{
    /*contrato del repositorio para subprocesos de contenedores, aqui se definen los métodos que
    deben implementarse para interactuar con la fuente de datos de subprocesos de contenedores*/
    public interface ISubprocesoContenedorRepositorio
    {
        //contrato para obtener subprocesos por contenedor y paso   
        Task<List<SubProcesosContenedor>> ObtenerPorContenedorYPasoAsync(
        Guid contenedorId,
        PasosContenedores paso);

        //contrato para agregar un subproceso
        Task AgregarAsync(SubProcesosContenedor subProceso);

        //contrato para verificar si un subproceso existe
        Task<bool> ExisteAsync(
        Guid contenedorId,
        PasosContenedores paso,
        string nombre);

    }
}
