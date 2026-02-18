
using MantenimientoDeAviones.Model;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoDeAviones.UI.Controllers
{
    public class MantenimientoDeAvionesInActivosController(ServicioApi servicioApi) : Controller
    {
        readonly ServicioApi _servicioApi = servicioApi;
        // GET: GestionDeAvionesInActivosController
        public async Task<ActionResult> Index()
        {
            var listaDeInactivos = await _servicioApi.ObtenerAvionesInActivosAsync();
            return View(listaDeInactivos);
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
