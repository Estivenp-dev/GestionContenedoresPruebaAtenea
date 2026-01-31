using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace SeguimientoContenedores.web.ViewModel
{
    //view model para crear un nuevo subproceso de contenedor
    public class CrearSubProcesoViewModel 
    {
        public Guid ContenedorId { get; set; }

        [Required]
        public string Nombre { get; set; } = null!;

        public bool ValorCheck { get; set; }

        public DateTime? Fecha { get; set; }
    }
}
