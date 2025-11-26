using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;  
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioMovimientos
    {
        private Context context;

        public RepositorioMovimientos()
        {
            context = new Context();
        }

        public IReadOnlyCollection<Movimiento> Listar()
        {
            return context.Movimientos.ToList().AsReadOnly();
        }

        public void Agregar(Movimiento movimiento)
        {
            context.Movimientos.Add(movimiento);
            context.SaveChanges();
        }

        public void Modificar(Movimiento movimiento)
        {
            context.Movimientos.Update(movimiento);
            context.SaveChanges();
        }

        public void Eliminar(Movimiento movimiento)
        {
            context.Movimientos.Remove(movimiento);
            context.SaveChanges();
        }

        public Movimiento? ObtenerPorId(int id)
        {
            return context.Movimientos.Find(id);
        }

        public IReadOnlyCollection<Movimiento> ListarPorCuentaId(CuentaCorriente cuenta)
        {
            return context.Movimientos
                .Where(m => m.CuentaCorrienteId == cuenta.ID)
                .OrderBy(m => m.Fecha)
                .ToList()
                .AsReadOnly();
        }
    }
}
