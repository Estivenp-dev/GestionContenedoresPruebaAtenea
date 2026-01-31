using SeguimientoContenedores.Domain.Entidades;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Application.Servicios
{
    //contrato del servicio de contenedores
    public interface IContenedorServicio
    {
        //contrato para crear un contenedor
        Task<Guid> CrearAsync(string numeroContenedor);

        //contrato para avanzar el paso del contenedor
        Task AvanzarPasoAsync(Guid contenedorId);

        //contrato para obtener un contenedor por su id
        Task<Contenedor?> ObtenerPorIdAsync(Guid id);

        //contrato para obtener todos los contenedores
        Task<List<Contenedor>> ObtenerTodosAsync();
    }
}
