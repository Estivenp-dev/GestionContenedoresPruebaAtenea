using SeguimientoContenedores.Domain.Entidades;
using SeguimientoContenedores.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Domain.Entidades
{
    // Entidad que representa los subprocesos asociados a cada contenedor
    public class SubProcesosContenedor
    {
        public Guid Id { get; set; }
        public Guid ContainerId { get; set; }
        public PasosContenedores Paso { get; set; }
        public string Nombre { get; set; } = null!;
        public bool? ComprobarValor { get; set; }
        public DateTime? FechaValor { get; set; }
        public string? RutaArchivo { get; set; }
        public DateTime CreadoEn { get; set; }

        // Propiedad de navegación hacia la entidad Contenedor
        public Contenedor Contenedor { get; set; } = null!;


    }
}
