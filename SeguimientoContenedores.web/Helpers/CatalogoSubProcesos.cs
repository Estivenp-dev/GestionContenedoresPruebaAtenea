using SeguimientoContenedores.Domain.Enums;
using SeguimientoContenedores.web.ViewModel;

namespace SeguimientoContenedores.web.Helpers
{
    public class CatalogoSubProcesos
    {
        //método para obtener la lista de definiciones de subprocesos
        public static List<DefinicionSubProcesoViewModel> Obtener()
        {
            return new List<DefinicionSubProcesoViewModel>
            {
            // Paso 1 – Reservar contenedor
            new() { Paso = PasosContenedores.Reservado, Nombre = "Seleccionar fecha", Tipo = TipoSubProcesoViewModel.Fecha },

            // Paso 2 - Contenedor cargado
            new() { Paso = PasosContenedores.Cargado, Nombre = "Seleccionar fecha", Tipo = TipoSubProcesoViewModel.Fecha },
            new() { Paso = PasosContenedores.Cargado, Nombre = "Adjuntar factura", Tipo = TipoSubProcesoViewModel.Archivo },
            new() { Paso = PasosContenedores.Cargado, Nombre = "Adjuntar packing list", Tipo = TipoSubProcesoViewModel.Archivo },
            new() { Paso = PasosContenedores.Cargado, Nombre = "Confirmar INVIMA correcto", Tipo = TipoSubProcesoViewModel.Archivo },
            new() { Paso = PasosContenedores.Cargado, Nombre = "Confirmar SKU correctos", Tipo = TipoSubProcesoViewModel.Check },

            // Paso 3 / – En puerto de origen
            new() { Paso = PasosContenedores.EnPuertoDeOrigen, Nombre = "Seleccionar fecha", Tipo = TipoSubProcesoViewModel.Fecha },

            // Paso 4 -Zarpado de puerto de origen
            new() { Paso = PasosContenedores.Zarpado, Nombre = "Seleccionar fecha", Tipo = TipoSubProcesoViewModel.Fecha },
            new() { Paso = PasosContenedores.Zarpado, Nombre = "Factura verificada y enviada a OPEN", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.Zarpado, Nombre = "Envío a agencia de aduanas", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.Zarpado, Nombre = "Registro VUCE iniciado", Tipo = TipoSubProcesoViewModel.Check },

            // paso 7 - Finalización entrega DTA
            new() { Paso = PasosContenedores.FinalizacionEntregaDTA, Nombre = "Solicitar turno en puerto", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.FinalizacionEntregaDTA, Nombre = "Garantizar un camión", Tipo = TipoSubProcesoViewModel.Check },


            // Paso 8 – En zona franca
            new() { Paso = PasosContenedores.ZonaFranca, Nombre = "Avisar a la DIAN la llegada", Tipo = TipoSubProcesoViewModel.Check },


            // Paso 9 – Nacionalización
            new() { Paso = PasosContenedores.Nacionalizacion, Nombre = "Recibos de pago generados", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.Nacionalizacion, Nombre = "Impuestos pagados (documentos)", Tipo = TipoSubProcesoViewModel.Archivo },
            new() { Paso = PasosContenedores.Nacionalizacion, Nombre = "Selectividad", Tipo = TipoSubProcesoViewModel.Check },


            // PASO 11 – Entrega en bodega

            new() { Paso = PasosContenedores.EntregaBodega, Nombre = "Verificación de cantidades", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.EntregaBodega, Nombre = "Liquidación de costos", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.EntregaBodega, Nombre = "Cálculo de precios", Tipo = TipoSubProcesoViewModel.Check },
            new() { Paso = PasosContenedores.EntregaBodega, Nombre = "Divisas informadas al banco", Tipo = TipoSubProcesoViewModel.Check},
            new() { Paso = PasosContenedores.EntregaBodega, Nombre = "Ingreso del contenedor al sistema contable", Tipo = TipoSubProcesoViewModel.Check }
            };



        }
    }
}
