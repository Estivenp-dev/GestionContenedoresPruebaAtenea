using SeguimientoContenedores.Domain.Enums;

namespace SeguimientoContenedores.web.ViewModel
{
    //view model para la definición de subprocesos
    public class DefinicionSubProcesoViewModel
    {
        public PasosContenedores Paso { get; set; }
        public string Nombre { get; set; } = null!;
        public TipoSubProcesoViewModel Tipo { get; set; }
    }
}
