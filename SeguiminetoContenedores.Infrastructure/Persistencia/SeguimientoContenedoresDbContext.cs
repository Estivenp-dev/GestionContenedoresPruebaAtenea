using SeguimientoContenedores.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using SeguimientoContenedores.Domain.Entidades;
using System;

namespace SeguiminetoContenedores.Infrastructure.Persistencia;

public class SeguimientoContenedoresDbContext : DbContext
{
    // Constructor que recibe las opciones de configuración del DbContext
    public SeguimientoContenedoresDbContext(DbContextOptions<SeguimientoContenedoresDbContext> options)
        : base(options)
    {
    }

    // DbSet para la entidad Contenedor
    public DbSet<Contenedor> Contenedores => Set<Contenedor>();

    // DbSet para la entidad SubProcesosContenedor
    public DbSet<SubProcesosContenedor> SubprocesosContenedores=> Set<SubProcesosContenedor>();

    // Configuración del modelo usando las configuraciones definidas.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
        typeof(SeguimientoContenedoresDbContext).Assembly);
    }
}
