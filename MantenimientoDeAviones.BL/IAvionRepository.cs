using MantenimientoDeAviones.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MantenimientoDeAviones.BL
{
    public interface IAvionRepository
    {
        Task<Avion?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Avion>> ObtenerAsync();
        Task AgregarAsync(Avion persona);
        Task ActualizarAsync(Avion persona);
        Task EliminarAsync(int id);
        Task ActivarAsync(int id);
        Task DesActivarAsync(int id);
        Task<IEnumerable<Avion>> ObtenerActivosAsync();
        Task<IEnumerable<Avion>> ObtenerInActivosAsync();
    }
}
