using MantenimientoDeAviones.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoDeAviones.UI.Controllers
{
    public class MantenimientoDeAvionesActivosController(ServicioApi servicioApi) : Controller
    {
        readonly ServicioApi _servicioApi = servicioApi;
        // GET: GestionDeAvionesActivosController
        public async Task<ActionResult> Index()
        {
            var listaDeActivos = await _servicioApi.ObtenerAvionesActivosAsync();
            return View(listaDeActivos);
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

    }
}
