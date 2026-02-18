using MantenimientoDeAviones.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MantenimientoDeAviones.BL
{
    public interface IAdministradorDeAviones
    {
        Task ActiveAsync(int id);
        Task DesActiveAsync(int id);
        Task AgregueAsync(Avion avion);
        Task<IEnumerable<Avion>> ObtengaLaListaAsync();
        Task<IEnumerable<Avion>> ObtengaLaListaDeActivosAsync();
        Task<IEnumerable<Avion>> ObtengaLaListaDeInActivosAsync();
        Task<Avion?> ObtengaElAvionAsync(int id);
        Task EditeElAvionAsync(Avion avion);
    }
}
