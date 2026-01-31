using SeguimientoContenedores.Application.Servicios;
using Microsoft.AspNetCore.Mvc;
using SeguimientoContenedores.web.ViewModel;
using SeguimientoContenedores.web.Helpers;


namespace SeguimientoContenedores.web.Controllers

{//controlador para manejar las operaciones relacionadas con los contenedores
    public class ContenedorController : Controller
    {//inyeccion del servicio de contenedores
        private readonly IContenedorServicio _contenedorServicio;
        private readonly ISubProcesoContenedorServicio _subProcesoServicio;

        //inyeccion de dependencias
        public ContenedorController(IContenedorServicio contenedorServicio,
                                    ISubProcesoContenedorServicio subProcesoServicio)
        {
            _contenedorServicio = contenedorServicio;
            _subProcesoServicio = subProcesoServicio;
        }

        // Acción para listar todos los contenedores
        public async Task<IActionResult> Index()
        {
            var contenedores = await _contenedorServicio.ObtenerTodosAsync();

            var vm = contenedores.Select(x => new ListaContenedoresViewModel
            {
                Id = x.Id,
                NumeroContenedor = x.NumeroContenedor,
                PasoActual = x.PasoActual,
                Estado = x.Estado
            }).ToList();

            return View(vm);
        }

        // Acción para mostrar el formulario de creación de un nuevo contenedor
        public IActionResult Create()
        {
            return View();
        }

        //accion para crear un nuevo contenedor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearContenedorViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _contenedorServicio.CrearAsync(model.NumeroContenedor);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.NumeroContenedor),
                    ex.Message);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }


        // Acción para mostrar los detalles de un contenedor específico
        public async Task<IActionResult> Details(Guid id)
        {
            var contenedor = await _contenedorServicio.ObtenerPorIdAsync(id);

            if (contenedor == null)
                return NotFound();

            var subprocesos =
                await _subProcesoServicio.ObtenerDelPasoAsync(
                    contenedor.Id,
                    contenedor.PasoActual);

            var vm = new DetalleContenedorViewModel
            {
                Id = contenedor.Id,
                NumeroContenedor = contenedor.NumeroContenedor,
                PasoActual = contenedor.PasoActual,
                Estado = contenedor.Estado,

                
                SubProcesos = subprocesos.Select(x => new SubProcesoViewModel
                {
                    Nombre = x.Nombre,
                    ValorCheck = x.ComprobarValor,
                    Fecha = x.FechaValor,
                    RutaArchivo = x.RutaArchivo
                }).ToList(),

                NuevoSubProceso = new CrearSubProcesoViewModel
                {
                    ContenedorId = contenedor.Id
                }
            };

            var definiciones = CatalogoSubProcesos.Obtener()
                .Where(x => x.Paso == contenedor.PasoActual)
                .ToList();

            vm.DefinicionesSubProceso = definiciones;


            return View(vm);
        }

        // Acción para avanzar el paso del contenedor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AvanzarPaso(Guid id)
        {
            try
            {
                await _contenedorServicio.AvanzarPasoAsync(id);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // Acción para crear un nuevo subproceso para el contenedor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearSubProceso(CrearSubProcesoViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Details),
                    new { id = model.ContenedorId });

            var contenedor =
                await _contenedorServicio.ObtenerPorIdAsync(model.ContenedorId);

            if (contenedor == null)
                return NotFound();

            var definicion = CatalogoSubProcesos.Obtener()
            .FirstOrDefault(x =>
                x.Paso == contenedor.PasoActual &&
                x.Nombre == model.Nombre);

            if (definicion == null)
            {
                TempData["Error"] = "Subproceso no válido.";
                return RedirectToAction(nameof(Details),
                    new { id = model.ContenedorId });
            }

            if (definicion.Tipo == TipoSubProcesoViewModel.Fecha
                && !model.Fecha.HasValue)
            {
                TempData["Error"] = "Debe seleccionar una fecha para este subproceso.";
                return RedirectToAction(nameof(Details),
                    new { id = model.ContenedorId });
            }




            try
            {
                bool? valorCheck = model.Fecha.HasValue
                    ? null
                    : model.ValorCheck;

                await _subProcesoServicio.RegistrarAsync(
                    model.ContenedorId,
                    contenedor.PasoActual,
                    model.Nombre,
                    valorCheck,
                    model.Fecha,
                    null);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details),
                new { id = model.ContenedorId });
        }




    }






}
