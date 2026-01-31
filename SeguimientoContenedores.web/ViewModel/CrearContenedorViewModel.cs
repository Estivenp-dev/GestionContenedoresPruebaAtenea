using System.ComponentModel.DataAnnotations;

namespace SeguimientoContenedores.web.ViewModel
{
    //view model para crear un nuevo contenedor
    public class CrearContenedorViewModel
    {
        [Required(ErrorMessage = "El número de contenedor es obligatorio")]
        [StringLength(20)]
        public string NumeroContenedor { get; set; } = null!;
    }
}
