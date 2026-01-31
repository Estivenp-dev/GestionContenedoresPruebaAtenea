namespace SeguimientoContenedores.web.ViewModel
{
    //view model para representar un subproceso de contenedor
    public class SubProcesoViewModel
    {
        public string Nombre { get; set; } = null!;
        public bool? ValorCheck { get; set; }
        public DateTime? Fecha { get; set; }
        public string? RutaArchivo { get; set; }
    }
}
