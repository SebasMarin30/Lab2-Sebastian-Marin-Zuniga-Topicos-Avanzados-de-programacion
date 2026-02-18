using MantenimientoDeAviones.Model;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoDeAviones.UI.Controllers
{
    public class MantenimientoDeAvionesController(ServicioApi servicioApi) : Controller
    {
        // GET: MantenimientoDeAvionesController
        public async Task<ActionResult> Index(string nombre, string estado)
        {
            List<Avion> listaDeAviones;
            if (string.Equals(estado, "InActivos", StringComparison.OrdinalIgnoreCase))
            {
                listaDeAviones = await servicioApi.ObtenerAvionesInActivosAsync();
            }
            else if (string.Equals(estado, "Activos", StringComparison.OrdinalIgnoreCase))
            {
                listaDeAviones = await servicioApi.ObtenerAvionesActivosAsync();
            }
            else
            {
                listaDeAviones = await servicioApi.ObtenerAvionesAsync();
            }

            if (!string.IsNullOrEmpty(nombre))
            {
                listaDeAviones = listaDeAviones
                    .Where(p => p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            return View(listaDeAviones);
        }

        // GET: MantenimientoDeAvionesController/Details/5
        public async Task<ActionResult> Detalles(int id)
        {
            Avion avion = await servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }

        // GET: MantenimientoDeAvionesController/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: MantenimientoDeAvionesController/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Crear(Model.Avion avion)
        {
            try
            {
                await servicioApi.AgregarAvionAsync(avion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MantenimientoDeAvionesController/Edit
        public async Task<ActionResult> Editar(int id)
        {
            Avion avion = await servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }

        // POST: MantenimientoDeAvionesController/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(Model.Avion avion)
        {
            try
            {
                await servicioApi.EditarAvionAsync(avion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: GestionDeAvionesActivosController/InActivar
        public async Task<ActionResult> InActivar(int id)
        {
            Avion avion = await servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }

        // POST: GestionDeAvionesActivosController/InActivar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> InActivar(Model.Avion avion)
        {
            try
            {
                await servicioApi.DesActiveAvionAsync(avion.Id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        // GET: GestionDeAvionesActivosController/Activar
        public async Task<ActionResult> Activar(int id)
        {
            Avion avion = await servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }
        // POST: GestionDeAvionesActivosController/Activar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Activar(Model.Avion avion)
        {
            try
            {
                await servicioApi.ActiveAvionAsync(avion.Id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
