using Entidades;
using Microsoft.EntityFrameworkCore;

namespace Modelo
{
    public class Context : DbContext
    {
        //Rellenar la cadena para testear
        private string conexion = "";

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<CuentaCorriente> Cuentas { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(conexion);
    }
}
