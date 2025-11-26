using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioClientes
    {
        private Context context;

        public RepositorioClientes()
        {
            context = new Context();
        }

        public IReadOnlyCollection<Cliente> Listar()
        {
            return context.Clientes.ToList().AsReadOnly();
        }

        public Cliente? ObtenerPorId(int id)
        {
            // Busca un cliente por su ID 
            return context.Clientes.Find(id);
        }

        public void Agregar(Cliente cliente)
        {
            context.Clientes.Add(cliente);
            context.SaveChanges();
        }

        public void Modificar(Cliente cliente)
        {
            context.Clientes.Update(cliente);
            context.SaveChanges();
        }

        public void Eliminar(Cliente cliente)
        {
            context.Clientes.Remove(cliente);
            context.SaveChanges();
        }

        // verifica si el cliente ya existe por el dni, usado en validaciones
        public bool ExisteCliente(int dni)
        {
            return context.Clientes.Any(x => x.DNI == dni);
        }
    }
}
