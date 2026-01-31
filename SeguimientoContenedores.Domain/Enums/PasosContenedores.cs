using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoContenedores.Domain.Enums
{
    // Pasos del contenedor manejado con enums
    public enum PasosContenedores
    {
        Reservado = 1,
        Cargado = 2,
        EnPuertoDeOrigen = 3,
        Zarpado = 4,
        EnTransito = 5,
        LlegadoDestino = 6,
        FinalizacionEntregaDTA = 7,
        ZonaFranca = 8,
        Nacionalizacion = 9,
        SolicitudDeRecogida = 10,
        EntregaBodega = 11


    }
}
