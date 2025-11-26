using Entidades;
using Microsoft.Data.SqlClient.DataClassification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioCuentas
    {
        private Context context;

        public RepositorioCuentas()
        {
            context = new Context();
        }

        public IReadOnlyCollection<CuentaCorriente> Listar()
        {
            return context.Cuentas.ToList().AsReadOnly();
        }

        public void Agregar(CuentaCorriente cuenta)
        {
            context.Cuentas.Add(cuenta);
            context.SaveChanges();
        }

        public void Modificar(CuentaCorriente cuenta)
        {
            context.Cuentas.Update(cuenta);
            context.SaveChanges();
        }

        public void Eliminar(CuentaCorriente cuenta)
        {
            context.Cuentas.Remove(cuenta);
            context.SaveChanges();
        }

        public List<CuentaCorriente> BuscarPorIdCliente(int id)
        {
            // Busca y devuelve todas las cuentas que tienen el ID de cliente especificado.
            return context.Cuentas.Where(c => c.IDTitular == id).ToList();
        }

        public CuentaCorriente? ObtenerPorId(int id)
        {
            // Busca una cuenta por su ID
            return context.Cuentas.Find(id);
        }

        public void BorrarCuentasCliente(int id)
        {
            // Busca todas las cuentas de un cliente.
            var cuentasCliente = context.Cuentas.Where(c => c.IDTitular == id).ToList();

            // Elimina cada cuenta individualmente y guarda los cambios después de cada eliminación.
            foreach (var cuenta in cuentasCliente)
            {
                context.Cuentas.Remove(cuenta);
                context.SaveChanges();
            }
        }
    }
}
