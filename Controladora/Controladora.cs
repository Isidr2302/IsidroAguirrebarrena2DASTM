using Entidades;
using Modelo;
using System.Net;

namespace Controladora
{
    public class Controladora
    {
        private RepositorioClientes repositorioCliente = new RepositorioClientes();
        private RepositorioCuentas repositorioCuenta = new RepositorioCuentas();
        private RepositorioMovimientos repositorioMovimiento = new RepositorioMovimientos();

        private static Controladora? instancia;

        // Patron singleton        
        public static Controladora Instancia
        {
            get
            {
                if (instancia == null)
                    return instancia = new Controladora();

                return instancia;
            }
        }


        //----------------------------------METODOS CLIENTES----------------------------------//

        //lista a todos los clientes
        public IReadOnlyCollection<Cliente> ListarClientes()
        {
            return repositorioCliente.Listar();
        }

        //obtiene un cliente por su ID.
        public Cliente ObtenerClientePorId(int clienteId)
        {
            return repositorioCliente.ObtenerPorId(clienteId);
        }

        //agrega los clientes
        public string AgregarClientes(Cliente cliente)
        {
            bool yaExiste = repositorioCliente.ExisteCliente(cliente.DNI);

            if (!yaExiste)
            {
                repositorioCliente.Agregar(cliente);
                return "El cliente se agrego con exito";
            }
            else
            {
                return "El cliente ya existe en la base de datos";
            }
        }

        //Modifica los clientes y sus cuentas y movimientos asociados
        public string ModificarClientes(int clienteId, Cliente cliente)
        {
            Cliente clienteAModificar = ObtenerClientePorId(clienteId);

            if (clienteAModificar != null)
            {
                // Actualiza las propiedades
                clienteAModificar.Nombre = cliente.Nombre;
                clienteAModificar.Apellido = cliente.Apellido;
                clienteAModificar.DNI = cliente.DNI;
                clienteAModificar.Telefono = cliente.Telefono;

                repositorioCliente.Modificar(clienteAModificar);
                return "El cliente se modifico con éxito";
            }
            else
            {
                return "Error: El cliente seleccionado no existe en la base de datos.";
            }
        }

        //elimina los clientes
        public string EliminarClientes(int clienteId)
        {
            var clienteAEliminar = repositorioCliente.ObtenerPorId(clienteId);

            if (clienteAEliminar != null)
            {
                // Elimina los movimientos de todas las cuentas del cliente
                List<CuentaCorriente> CuentasCliente = repositorioCuenta.BuscarPorIdCliente(clienteId);
                foreach (CuentaCorriente cuenta in CuentasCliente)
                {
                    foreach (var movimiento in repositorioMovimiento.ListarPorCuentaId(cuenta))
                    {
                        repositorioMovimiento.Eliminar(movimiento);
                    }
                }

                // Elimina las cuentas y luego el cliente
                repositorioCuenta.BorrarCuentasCliente(clienteAEliminar.ID);
                repositorioCliente.Eliminar(clienteAEliminar);

                return "El cliente se elimino con exito";
            }
            else
            {
                return "Error: El cliente seleccionado no existe en la base de datos.";
            }
        }

        //----------------------------------METODOS CUENTAS----------------------------------//

        //lista a todas las cuentas
        public IReadOnlyCollection<CuentaCorriente> ListarCuentas()
        {
            return repositorioCuenta.Listar();
        }

        //lista las cuentas por su cliente
        public IReadOnlyCollection<CuentaCorriente> ListarCuentasPorCliente(int id)
        {
            return repositorioCuenta.BuscarPorIdCliente(id);
        }

        //agrega las cuentas
        public string AgregarCuentas(CuentaCorriente cuenta)
        {
            repositorioCuenta.Agregar(cuenta);
            return "La cuenta se agrego con exito";
        }

        //elimina los clientes
        public string EliminarCuenta(int id)
        {
            var CuentaABorrar = repositorioCuenta.ObtenerPorId(id);

            // Elimina todos los movimientos asociados a la cuenta
            foreach (var movimiento in repositorioMovimiento.ListarPorCuentaId(CuentaABorrar))
            {
                repositorioMovimiento.Eliminar(movimiento);
            }

            repositorioCuenta.Eliminar(CuentaABorrar);
            return "La cuenta se elimino con exito";
        }

        //actualiza el saldo de la cuenta en el repositorio
        public void ActualizarSaldoCuenta(int id)
        {
            var cuenta = repositorioCuenta.ObtenerPorId(id);
            cuenta.Saldo = ObtenerSaldoCuenta(cuenta);
            repositorioCuenta.Modificar(cuenta);
        }

        public decimal ObtenerSaldoCuenta(CuentaCorriente cuenta)
        {
            // Calcula el saldo de una cuenta, Creditos - Debitos
            List<Movimiento> movimientos = repositorioMovimiento.ListarPorCuentaId(cuenta).ToList();

            decimal totalCreditos = movimientos.Where(m => m.Tipo == "Credito").Sum(m => m.Monto);
            decimal totalDebitos = movimientos.Where(m => m.Tipo == "Debito").Sum(m => m.Monto);

            return totalCreditos - totalDebitos;
        }

        //----------------------------------METODOS MOVIMIENTOS----------------------------------//

        //lista a todos los movimientos
        public IReadOnlyCollection<Movimiento> ListarMovimientos()
        {
            return repositorioMovimiento.Listar();
        }

        //lista los movimientos por su cuenta
        public IReadOnlyCollection<Movimiento> ListarMovimientosPorCuenta(int id)
        {
            return repositorioMovimiento.Listar().Where(x => x.CuentaCorrienteId == id).ToList();
        }

        //agrega los movimientos
        public string AgregarMovimiento(Movimiento movimiento)
        {
            repositorioMovimiento.Agregar(movimiento);
            return "El movimiento se agrego con exito";
        }

        //modifica los movimientos
        public string ModificarMovimiento(Movimiento movimiento, int movimientoID)
        {
            var MovimientoAModificar = repositorioMovimiento.ObtenerPorId(movimientoID);

            if (MovimientoAModificar != null)
            {
                // Actualiza el movimiento
                MovimientoAModificar.CuentaCorrienteId = movimiento.CuentaCorrienteId;
                MovimientoAModificar.Tipo = movimiento.Tipo;
                MovimientoAModificar.Fecha = movimiento.Fecha;
                MovimientoAModificar.Monto = movimiento.Monto;
                MovimientoAModificar.Descripcion = movimiento.Descripcion;

                repositorioMovimiento.Modificar(MovimientoAModificar);
                return "El movimiento se modifico con exito";
            }
            else
            {
                return "Error: El movimiento seleccionado no existe en la base de datos";
            }
        }

        //elimina los movimientos
        public string EliminarMovimiento(int id)
        {
            var MovimientoABorrar = repositorioMovimiento.ObtenerPorId(id);
            repositorioMovimiento.Eliminar(MovimientoABorrar);
            return "El movimiento se elimino con exito";
        }
    }
}
