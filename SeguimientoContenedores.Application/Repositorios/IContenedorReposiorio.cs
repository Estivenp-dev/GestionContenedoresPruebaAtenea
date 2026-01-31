using SeguimientoContenedores.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SeguimientoContenedores.Application.Repositorios
{
    /*contrato del repositorio de contenedores, aquí se definen los métodos que deben implementarse para interactuar
    con la fuente de datos de contenedores*/
    public interface IContenedorReposiorio
    {
        //contrato del repositorio para obtener objeto contenedor por id
        Task<Contenedor?> ObtenerPorIdAsync(Guid id);

        //contrato del repositorio para agregar un nuevo contenedor
        Task AgregarAsync(Contenedor contenedor);

        //contrato del repositorio para actualizar un contenedor existente
        Task ActualizarAsync(Contenedor contenedor);

        //contrato del repositorio para eliminar un contenedor
        Task EliminarAsync(Contenedor contenedor);

        //contrato del repositorio para obtener todos los contenedores
        Task<List<Contenedor>> ObtenerTodosAsync();

        //contrato del repositorio para verificar si existe un contenedor por su numero
        Task<bool> ExisteNumeroAsync(string numeroContenedor);


    }
}
