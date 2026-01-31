using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SeguimientoContenedores.Application.Repositorios;
using SeguimientoContenedores.Domain.Entidades;
using SeguimientoContenedores.Domain.Enums;
using SeguiminetoContenedores.Infrastructure.Persistencia;

namespace SeguiminetoContenedores.Infrastructure.Repositorio
{
    // Implementación del repositorio para SubProcesosContenedor
    public class SubProcesoContenedorRepositorio : ISubprocesoContenedorRepositorio
    {
        //inyección del contexto de la base de datos
        private readonly SeguimientoContenedoresDbContext _context;

        // Constructor que recibe el contexto de la base de datos
        public SubProcesoContenedorRepositorio(
            SeguimientoContenedoresDbContext context)
        {
            _context = context;
        }

        //servicio para obtener los subprocesos asociados a un contenedor y paso específico
        public async Task<List<SubProcesosContenedor>>
            ObtenerPorContenedorYPasoAsync(
                Guid contenedorId,
                PasosContenedores paso)
        {
            return await _context.SubprocesosContenedores
                .Where(x => x.ContainerId == contenedorId &&
                            x.Paso == paso)
                .OrderBy(x => x.CreadoEn)
                .ToListAsync();
        }

        // Servicio para agregar un nuevo subproceso
        public async Task AgregarAsync(SubProcesosContenedor subProceso)
        {
            _context.SubprocesosContenedores.Add(subProceso);
            await _context.SaveChangesAsync();
        }

        // Servicio para verificar si un subproceso ya existe para un contenedor y paso específico
        public async Task<bool> ExisteAsync(
        Guid contenedorId,
        PasosContenedores paso,
        string nombre)
        {
            return await _context.SubprocesosContenedores.AnyAsync(x =>
                x.ContainerId == contenedorId &&
                x.Paso == paso &&
                x.Nombre == nombre);
        }


    }
}
