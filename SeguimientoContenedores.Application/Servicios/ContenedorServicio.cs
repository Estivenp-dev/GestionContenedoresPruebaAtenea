using SeguimientoContenedores.Application.Repositorios;
using SeguimientoContenedores.Domain.Entidades;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Application.Servicios
{
    //implementacion del servicio de contenedores
    public class ContenedorServicio : IContenedorServicio
    {
        //inyeccion de dependencias del repositorio de contenedores
        private readonly IContenedorReposiorio _contenedorRepository;
        //constructor
        public ContenedorServicio(IContenedorReposiorio contenedorRepository)
        {
            _contenedorRepository = contenedorRepository;
        }

        //servicio para crear un nuevo contenedor
        public async Task<Guid> CrearAsync(string numeroContenedor)
        {
            //validar si ya existe un contenedor con el mismo numero
            var existe = await _contenedorRepository
            .ExisteNumeroAsync(numeroContenedor);

            if (existe)
                throw new InvalidOperationException(
                    "Ya existe un contenedor con ese número.");

            var contenedor = new Contenedor(numeroContenedor);

            await _contenedorRepository.AgregarAsync(contenedor);

            return contenedor.Id;

        }

        //servicio para avanzar el paso del contenedor
        public async Task AvanzarPasoAsync(Guid contenedorId)
        {
            var contenedor = await _contenedorRepository.ObtenerPorIdAsync(contenedorId);

            //validamos si el contenedor existe
            if (contenedor == null)
                throw new InvalidOperationException("Contenedor no encontrado.");

            contenedor.CompletarPasoActual();

            await _contenedorRepository.ActualizarAsync(contenedor);
        }

        //servicio para obtener contenedor por id
        public async Task<Contenedor?> ObtenerPorIdAsync(Guid id)
        {
            return await _contenedorRepository.ObtenerPorIdAsync(id);
        }

        //servicio para obtener todos los contenedores
        public async Task<List<Contenedor>> ObtenerTodosAsync()
        {
            return await _contenedorRepository.ObtenerTodosAsync();
        }


    }
}
