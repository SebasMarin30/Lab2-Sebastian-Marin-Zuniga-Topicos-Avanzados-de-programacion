using Microsoft.EntityFrameworkCore;


namespace MantenimientoDeAviones.DA
{
    public class DBContexto : DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options) : base(options)
        {
        }
        public DbSet<Model.Avion> Aviones { get; set; }
    }
}
