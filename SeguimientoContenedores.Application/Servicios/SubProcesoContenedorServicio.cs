using SeguimientoContenedores.Application.Repositorios;
using SeguimientoContenedores.Domain.Entidades;
using SeguimientoContenedores.Domain.Enums;

using System;

namespace SeguimientoContenedores.Application.Servicios
{
    public class SubProcesoContenedorServicio : ISubProcesoContenedorServicio
    {
        private readonly ISubprocesoContenedorRepositorio _repositorio;

        public SubProcesoContenedorServicio(
            ISubprocesoContenedorRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        //implementacion del metodo para obtener subprocesos por contenedor y paso
        public async Task<List<SubProcesosContenedor>> ObtenerDelPasoAsync(
            Guid contenedorId,
            PasosContenedores paso)
        {
            return await _repositorio
                .ObtenerPorContenedorYPasoAsync(contenedorId, paso);
        }

        //implementacion del metodo para registrar un subproceso
        public async Task RegistrarAsync(
            Guid contenedorId,
            PasosContenedores paso,
            string nombre,
            bool? valorCheck,
            DateTime? fecha,
            string? rutaArchivo)
        {
            var existe = await _repositorio.ExisteAsync(
                contenedorId,
                paso,
                nombre);

            if (existe)
                throw new InvalidOperationException(
                    "Este subproceso ya fue registrado para este paso.");

            var sub = new SubProcesosContenedor
            {
                Id = Guid.NewGuid(),
                ContainerId = contenedorId,
                Paso = paso,
                Nombre = nombre,
                ComprobarValor = valorCheck,
                FechaValor = fecha,
                RutaArchivo = rutaArchivo,
                CreadoEn = DateTime.UtcNow
            };

            await _repositorio.AgregarAsync(sub);
        }

    }
}
