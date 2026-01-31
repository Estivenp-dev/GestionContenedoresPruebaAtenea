using Microsoft.EntityFrameworkCore;
using SeguiminetoContenedores.Infrastructure.Persistencia;
using SeguimientoContenedores.Application.Repositorios;
using SeguimientoContenedores.Domain.Entidades;

namespace SeguiminetoContenedores.Infrastructure.Repositorio;

//implementacion del repositorio de contenedores
public class ContenedorRepository : IContenedorReposiorio
{
    //inyeccion de dependencias
    private readonly SeguimientoContenedoresDbContext _context;
    //constructor
    public ContenedorRepository(SeguimientoContenedoresDbContext context)
    {
        _context = context;
    }

    //servico para aggrgegar contenedor en la base de datos
    public async Task AgregarAsync(Contenedor contenedor)
    {
        _context.Contenedores.Add(contenedor);
        await _context.SaveChangesAsync();
    }

    //servicio para actualizar contenedor en la base de datos
    public async Task ActualizarAsync(Contenedor contenedor)
    {
        _context.Contenedores.Update(contenedor);
        await _context.SaveChangesAsync();
    }

    //servicio para eliminar contenedor en la base de datos
    public async Task EliminarAsync(Contenedor contenedor)
    {
        _context.Contenedores.Remove(contenedor);
        await _context.SaveChangesAsync();
    }

    //servicio para obtener contenedor por id
    public async Task<Contenedor?> ObtenerPorIdAsync(Guid id)
    {
        return await _context.Contenedores
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    //servicio para obtener todos los contenedores
    public async Task<List<Contenedor>> ObtenerTodosAsync()
    {
        return await _context.Contenedores
            .OrderBy(x => x.CreadoEn)
            .ToListAsync();
    }
    //servicio para verificar si existe un contenedor por su numero
    public async Task<bool> ExisteNumeroAsync(string numeroContenedor)
    {
        return await _context.Contenedores
            .AnyAsync(x => x.NumeroContenedor == numeroContenedor);
    }

}
