using SeguimientoContenedores.Domain.Enums;

namespace SeguimientoContenedores.Domain.Entidades;

public class Contenedor
{
    //propiedades entidad contenedor 
    public Guid Id { get; private set; }

    public string NumeroContenedor { get; private set; } = null!;

    public PasosContenedores PasoActual{ get; private set; }

    public EstadoContenedor Estado { get; private set; }

    public DateTime CreadoEn { get; private set; }

    public DateTime EditadoEn { get; private set; }

    // Constructor privado para EF Core
    private Contenedor() { }

    // Constructor contenedor, donde se inicializan las propiedades y se valida que el número no sea nulo o vacío
    public Contenedor(string numeroContenedor )
    {
        if (string.IsNullOrWhiteSpace(numeroContenedor))
            throw new ArgumentException("El número de contenedor es obligatorio.", nameof(numeroContenedor));

        Id = Guid.NewGuid();
        NumeroContenedor = numeroContenedor;

        // todo contenedor siempre inicia en el paso 1
        PasoActual = PasosContenedores.Reservado;

        // siempre inicia en progreso
        Estado = EstadoContenedor.EnProceso;

        CreadoEn = DateTime.UtcNow;
        EditadoEn = DateTime.UtcNow;
    }

    //regla pura del negocio
    // Método para avanzar al siguiente paso
    public void CompletarPasoActual()
    {
        // validar que contenedor no esté completado
        if (Estado == EstadoContenedor.Completado)
            throw new InvalidOperationException("El contenedor ya fue entregado y no puede avanzar.");

        // validar que no esté en el último paso
        if (PasoActual== PasosContenedores.EntregaBodega)
            throw new InvalidOperationException("El contenedor ya se encuentra en el último paso.");

        // avanzar al siguiente paso
        var SiguientePaso = (PasosContenedores)((int)PasoActual+ 1);
        PasoActual = SiguientePaso;

        // cuando se llega al último paso, el proceso se considera finalizado
        if (PasoActual == PasosContenedores.EntregaBodega)
        {
            Estado = EstadoContenedor.Completado;
        }

        EditadoEn = DateTime.UtcNow;
    }
}
