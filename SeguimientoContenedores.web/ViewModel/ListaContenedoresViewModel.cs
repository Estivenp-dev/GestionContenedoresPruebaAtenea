using SeguimientoContenedores.Domain.Enums;



namespace SeguimientoContenedores.web.ViewModel

{
    //view model para listar contenedores
    public class ListaContenedoresViewModel
    {
        //propiedades del view model
        public Guid Id { get; set; }

        public string NumeroContenedor { get; set; } = null!;

        public PasosContenedores PasoActual { get; set; }

        public EstadoContenedor Estado { get; set; }
    }
}
