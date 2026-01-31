using SeguimientoContenedores.Domain.Enums;
using SeguimientoContenedores.web.ViewModel;


namespace SeguimientoContenedores.web.ViewModel
{
    //view model para el detalle del contenedor
    public class DetalleContenedorViewModel
    {
        public Guid Id { get; set; }
        public string NumeroContenedor { get; set; } = null!;
        public PasosContenedores PasoActual { get; set; }
        public EstadoContenedor Estado { get; set; }
        //lista de subprocesos
        public List<SubProcesoViewModel> SubProcesos { get; set; } = new();
        //propiedad para crear un nuevo subproceso
        public CrearSubProcesoViewModel NuevoSubProceso { get; set; }
            = new();
        //lista de definiciones de subprocesos
        public List<DefinicionSubProcesoViewModel> DefinicionesSubProceso { get; set; }
    =   new();


    }
}
