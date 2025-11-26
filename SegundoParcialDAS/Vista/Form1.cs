using Controladora;
using Entidades;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Vista
{
    public partial class Interfaz_principal : Form
    {
        public Interfaz_principal()
        {
            InitializeComponent();

            ActualizarDGVClientes();
            ActualizarCMBClientes();
            ActualizarDGVCuentas();
            ActualizarCMBCuenta();
            ActualizarDGVMovimientos();
            InicializarCMBTipoMovimiento();
        }

        private void ActualizarDGVClientes()
        {
            ClientesDGV.DataSource = null;
            ClientesDGV.DataSource = Controladora.Controladora.Instancia.ListarClientes().ToList();
        }

        private void ActualizarDGVCuentas()
        {
            CuentasDGV.DataSource = null;
            CuentasDGV.DataSource = Controladora.Controladora.Instancia.ListarCuentas().ToList();
        }
        private void ActualizarDGVMovimientos()
        {
            MovimientosDGV.DataSource = null;
            MovimientosDGV.DataSource = Controladora.Controladora.Instancia.ListarMovimientos().ToList();
        }

        private void ActualizarCMBClientes()
        {
            ClienteCMB.DataSource = null;
            ClienteCMB.DataSource = Controladora.Controladora.Instancia.ListarClientes().ToList();
            ClienteCMB.DisplayMember = "Nombre";
            ClienteCMB.ValueMember = "ID";
        }

        private void ActualizarCMBCuenta()
        {
            CuentaCMB.DataSource = null;
            CuentaCMB.DataSource = Controladora.Controladora.Instancia.ListarCuentas().ToList();
            CuentaCMB.DisplayMember = "Id";
            CuentaCMB.ValueMember = "Id";
        }

        private void InicializarCMBTipoMovimiento()
        {
            TipoMovimientoCMB.Items.Clear();
            TipoMovimientoCMB.Items.Add("Credito");
            TipoMovimientoCMB.Items.Add("Debito");
        }

        private bool ValidarDNI(string dni)
        {
            const string patronDNI = @"^\d{7,8}$";  // Validacion con expresiones regulares del dni
            return Regex.IsMatch(dni, patronDNI);
        }

        private bool ValidarTelefono(string telefono)
        {
            const string patronTelefono = @"^(\+\d{1,3}\s?)?(\d[\s-]?){7,15}$";  // Validacion con expresiones regulares del telefono
            return Regex.IsMatch(telefono, patronTelefono);
        }

        private void AgregarClienteBTN_Click(object sender, EventArgs e)
        {
            try
            {
                string dni = DNICLienteTXT.Text.Trim().Replace(".", "");
                string telefono = NroTelefonoClienteTXT.Text.Trim();

                // Validacion de campos de texto
                if (ClienteNombreTXT.Text == string.Empty)
                {
                    ClienteNombreTXT.Focus();
                    throw new DatosInvalidosException("El campo Nombre no puede estar vacío.");
                }

                if (ClienteApellidoTXT.Text == string.Empty)
                {
                    ClienteApellidoTXT.Focus();
                    throw new DatosInvalidosException("El campo Apellido no puede estar vacío.");
                }

                // Validacion de formato de DNI
                if (!ValidarDNI(dni))
                {
                    DNICLienteTXT.Focus();
                    throw new ErrorDeFormatoException("Error: El DNI debe contener entre 7 y 8 dígitos numéricos.");
                }

                // Validacion de formato de teléfono
                if (!ValidarTelefono(telefono))
                {
                    NroTelefonoClienteTXT.Focus();
                    throw new ErrorDeFormatoException("Error: El formato de Telefono es invalido. Intente con el formato: [Codigo de area] [XXXX-XXXX].");
                }

                // Creacion del objeto Cliente
                Cliente cliente = new Cliente
                {
                    Nombre = ClienteNombreTXT.Text.Trim(),
                    Apellido = ClienteApellidoTXT.Text.Trim(),
                    DNI = int.Parse(dni),
                    Telefono = telefono
                };

                // Operacion y manejo de interfaz visual
                string mensajeResultado = Controladora.Controladora.Instancia.AgregarClientes(cliente);
                MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarDGVClientes();
                ActualizarCMBClientes();

                ClienteNombreTXT.Clear();
                ClienteApellidoTXT.Clear();
                DNICLienteTXT.Clear();
                NroTelefonoClienteTXT.Clear();
            }
            catch (ErrorDeFormatoException ex)
            {
                MessageBox.Show(ex.Message, "Error: Formato Invalido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BorrarClienteBTN_Click(object sender, EventArgs e)
        {
            try
            {
                if (ClientesDGV.SelectedRows.Count == 0)
                {
                    throw new DatosInvalidosException("Error: Debe seleccionar un cliente para eliminar.");
                }

                // Procesa la fila seleccionada
                ClientesDGV.SelectedRows.Cast<DataGridViewRow>().ToList().ForEach(row =>
                {
                    int clienteId = (int)row.Cells["Id"].Value;

                    //da un mensaje de advertencia antes de eliminar
                    string mensajeAdvertencia =
                        "ADVERTENCIA: ¿Está seguro que desea eliminar al cliente? " +
                        "¡Se eliminarán permanentemente todas sus cuentas y sus movimientos asociados!";

                    DialogResult resultado = MessageBox.Show(
                        mensajeAdvertencia,
                        "CONFIRMAR ELIMINACIÓN DE CLIENTE Y CUENTAS",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Exclamation
                    );

                    //verifica si el usuario aprueba la operacion
                    if (resultado == DialogResult.Cancel)
                        throw new CancelarOperacionException("La operacion fue cancelada");
                    
                    else
                    {
                        // Realiza la eliminación y actualiza la interfaz visual
                        string mensajeResultado = Controladora.Controladora.Instancia.EliminarClientes(clienteId);
                        MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ActualizarDGVClientes();
                        ActualizarCMBClientes();
                        ActualizarDGVCuentas();
                        ActualizarCMBCuenta();
                        ActualizarDGVMovimientos();
                    }
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CancelarOperacionException ex)
            {
                MessageBox.Show(ex.Message, "Error: Operacion no autorizada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModificarClienteBTN_Click(object sender, EventArgs e)
        {
            try
            {
                if (ClientesDGV.SelectedRows.Count == 0)
                {
                    throw new DatosInvalidosException("Error: Debe seleccionar un cliente para modificar.");
                }

                // Procesa cada fila seleccionada (aunque la UI probablemente solo permita seleccionar una)
                ClientesDGV.SelectedRows.Cast<DataGridViewRow>().ToList().ForEach(row =>
                {
                    int clienteId = (int)row.Cells["Id"].Value;

                    try
                    {
                        string dni = DNICLienteTXT.Text.Trim().Replace(".", "");
                        string telefono = NroTelefonoClienteTXT.Text.Trim();

                        // Validación de campos de texto
                        if (ClienteNombreTXT.Text == string.Empty)
                        {
                            ClienteNombreTXT.Focus();
                            throw new DatosInvalidosException("El campo Nombre no puede estar vacío.");
                        }

                        if (ClienteApellidoTXT.Text == string.Empty)
                        {
                            ClienteApellidoTXT.Focus();
                            throw new DatosInvalidosException("El campo Apellido no puede estar vacío.");
                        }

                        // Validación de formato de DNI
                        if (!ValidarDNI(dni))
                        {
                            DNICLienteTXT.Focus();
                            throw new ErrorDeFormatoException("Error: El DNI debe contener entre 7 y 8 dígitos numéricos.");
                        }

                        // Validación de formato de teléfono
                        if (!ValidarTelefono(telefono))
                        {
                            NroTelefonoClienteTXT.Focus();
                            throw new ErrorDeFormatoException("Error: El formato de Telefono es invalido. Intente con el formato: [Codigo de area] [XXXX-XXXX].");
                        }

                        // Creación del objeto Cliente (con los nuevos datos del formulario)
                        Cliente cliente = new Cliente
                        {
                            Nombre = ClienteNombreTXT.Text.Trim(),
                            Apellido = ClienteApellidoTXT.Text.Trim(),
                            DNI = int.Parse(dni),
                            Telefono = telefono
                        };

                        // Operación y manejo de interfaz visual
                        string mensajeResultado = Controladora.Controladora.Instancia.ModificarClientes(clienteId, cliente);
                        MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ActualizarDGVClientes();
                        ActualizarCMBClientes();
                        ActualizarDGVCuentas();

                        ClienteNombreTXT.Clear();
                        ClienteApellidoTXT.Clear();
                        DNICLienteTXT.Clear();
                        NroTelefonoClienteTXT.Clear();
                    }
                    catch (ErrorDeFormatoException ex)
                    {
                        MessageBox.Show(ex.Message, "Error: Formato Invalido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (DatosInvalidosException ex)
                    {
                        MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarCuentaBTN_Click(object sender, EventArgs e)
        {
            try
            {
                //valida que el cmb no este vacio
                if (ClienteCMB.SelectedIndex == -1)
                {
                    ClienteCMB.Focus();
                    throw new DatosInvalidosException("El campo Titular no puede estar vacio.");
                }
                else
                {
                    CuentaCorriente cuenta = new CuentaCorriente
                    {
                        Saldo = 0,
                        IDTitular = (int)ClienteCMB.SelectedValue,
                        // Obtiene el nombre del titular usando el ID seleccionado
                        NombreTitular = Controladora.Controladora.Instancia.ObtenerClientePorId((int)ClienteCMB.SelectedValue).Nombre
                    };

                    string mensajeResultado = Controladora.Controladora.Instancia.AgregarCuentas(cuenta);
                    MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualiza la interfaz visual
                    ActualizarDGVCuentas();
                    ActualizarCMBCuenta();
                }
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BorrarCuentaBTN_Click(object sender, EventArgs e)
        {
            try
            {
                //valida se haya seleccionado una cuenta
                if (CuentasDGV.SelectedRows.Count == 0)
                {
                    throw new DatosInvalidosException("Error: Debe seleccionar una cuenta para eliminar.");
                }

                // Procesa la fila seleccionada
                CuentasDGV.SelectedRows.Cast<DataGridViewRow>().ToList().ForEach(row =>
                {
                    int cuentaID = (int)row.Cells["Id"].Value;

                    string mensajeAdvertencia =
                        "ADVERTENCIA: ¿Esta seguro que desea eliminar la cuenta? " +
                        "Se eliminaran permanentemente todos sus movimientos asociados";

                    DialogResult resultado = MessageBox.Show(
                        mensajeAdvertencia,
                        "CONFIRMAR ELIMINACIÓN DE CUENTAS",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Exclamation
                    );

                    //verifica si el usuario aprueba la operacion
                    if (resultado == DialogResult.Cancel)
                        throw new CancelarOperacionException("La operacion fue cancelada");

                    else
                    {
                        // Realiza la eliminación y actualiza la interfaz visual
                        string mensajeResultado = Controladora.Controladora.Instancia.EliminarCuenta(cuentaID);
                        MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ActualizarDGVCuentas();
                        ActualizarCMBCuenta();
                        ActualizarDGVMovimientos();
                    }
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CancelarOperacionException ex)
            {
                MessageBox.Show(ex.Message, "Error: Operacion no autorizada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarCuentasDGV_Click(object sender, EventArgs e)
        {
            try
            {
                //valida que el cmb no este vacio
                if (ClienteCMB.SelectedIndex == -1)
                {
                    ClienteCMB.Focus();
                    throw new DatosInvalidosException("El campo Titular no puede estar vacio.");
                }
                else
                {
                    int IDTitular = (int)ClienteCMB.SelectedValue;
                    CuentasDGV.DataSource = null;
                    // Filtra el DataGridView
                    CuentasDGV.DataSource = Controladora.Controladora.Instancia.ListarCuentasPorCliente(IDTitular).ToList();
                }
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void QuitarFiltro_Click(object sender, EventArgs e)
        {
            ActualizarDGVCuentas();
        }

        private void AgregarMovimientoBTN_Click(object sender, EventArgs e)
        {
            try
            {
                //Validaciones de los campos
                if (CuentaCMB.SelectedIndex == -1)
                {
                    CuentaCMB.Focus();
                    throw new DatosInvalidosException("El campo ID Cuenta no puede estar vacio.");
                }

                if (TipoMovimientoCMB.SelectedIndex == -1)
                {
                    TipoMovimientoCMB.Focus();
                    throw new DatosInvalidosException("El campo Tipo de Movimiento no puede estar vacio.");
                }

                if (MontoMovimientoTXT.Text == string.Empty)
                {
                    MontoMovimientoTXT.Focus();
                    throw new DatosInvalidosException("El campo Monto no puede estar vacío.");
                }

                if (int.Parse(MontoMovimientoTXT.Text) <= 0)
                {
                    MontoMovimientoTXT.Focus();
                    throw new MontoNegativoException("El campo Monto no acepta valores negativos.");
                }

                if (DescripcionMovimientoTXT.Text == string.Empty)
                {
                    DescripcionMovimientoTXT.Focus();
                    throw new DatosInvalidosException("El campo Descripcion no puede estar vacío.");
                }

                //creacion del Movimietno
                Movimiento movimiento = new Movimiento
                {
                    Monto = decimal.Parse(MontoMovimientoTXT.Text.Trim()),
                    Tipo = TipoMovimientoCMB.SelectedItem.ToString(),
                    Descripcion = DescripcionMovimientoTXT.Text.Trim(),
                    Fecha = DateOnly.FromDateTime(FechaMovimientoDTP.Value),
                    CuentaCorrienteId = (int)CuentaCMB.SelectedValue
                };

                //actualizacion de la interfaz visual
                string mensajeResultado = Controladora.Controladora.Instancia.AgregarMovimiento(movimiento);
                MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MontoMovimientoTXT.Clear();
                DescripcionMovimientoTXT.Clear();
                ActualizarDGVMovimientos();

                //actualiza el saldo de la cuenta
                Controladora.Controladora.Instancia.ActualizarSaldoCuenta((int)CuentaCMB.SelectedValue);
                ActualizarDGVCuentas();
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (MontoNegativoException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BorrarMovimientos_Click(object sender, EventArgs e)
        {
            try
            {
                // Valida que se haya seleccionado un movimiento
                if (MovimientosDGV.SelectedRows.Count == 0)
                {
                    throw new DatosInvalidosException("Error: Debe seleccionar un Movimiento para eliminar.");
                }

                // Procesa la fila seleccionada
                MovimientosDGV.SelectedRows.Cast<DataGridViewRow>().ToList().ForEach(row =>
                {
                    int movimientoID = (int)row.Cells["Id"].Value;
                    int cuentaID = (int)row.Cells["CuentaCorrienteId"].Value;

                    // Elimina el movimiento
                    string mensajeResultado = Controladora.Controladora.Instancia.EliminarMovimiento(movimientoID);
                    MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualiza el saldo y la interfaz visual
                    Controladora.Controladora.Instancia.ActualizarSaldoCuenta(cuentaID);

                    ActualizarDGVCuentas();
                    ActualizarDGVMovimientos();
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarMovimiento_Click(object sender, EventArgs e)
        {
            try
            {
                //valida que el cmb no este vacio
                if (CuentaCMB.SelectedIndex == -1)
                {
                    CuentaCMB.Focus();
                    throw new DatosInvalidosException("Se necesita una Cuenta para filtrar por Cuenta.");
                }
                else
                {
                    int CuentaId = (int)CuentaCMB.SelectedValue;
                    MovimientosDGV.DataSource = null;
                    // Filtra el DataGridView de Movimientos
                    MovimientosDGV.DataSource = Controladora.Controladora.Instancia.ListarMovimientosPorCuenta(CuentaId).ToList();
                }
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void QuitarFiltroMovimientos_Click(object sender, EventArgs e)
        {
            ActualizarDGVMovimientos();
        }

        private void EditarMovimientoBTN_Click(object sender, EventArgs e)
        {
            try
            {
                if (MovimientosDGV.SelectedRows.Count == 0)
                {
                    throw new DatosInvalidosException("Error: Debe seleccionar un Movimiento para modificar.");
                }

                // Procesa cada fila seleccionada
                MovimientosDGV.SelectedRows.Cast<DataGridViewRow>().ToList().ForEach(row =>
                {
                    int movimientoID = (int)row.Cells["Id"].Value;
                    int cuentaID = (int)row.Cells["CuentaCorrienteId"].Value;

                    // validacion de los campos
                    if (CuentaCMB.SelectedIndex == -1)
                    {
                        CuentaCMB.Focus();
                        throw new DatosInvalidosException("El campo ID Cuenta no puede estar vacio.");
                    }

                    if (TipoMovimientoCMB.SelectedIndex == -1)
                    {
                        TipoMovimientoCMB.Focus();
                        throw new DatosInvalidosException("El campo Tipo de Movimiento no puede estar vacio.");
                    }

                    if (MontoMovimientoTXT.Text == string.Empty)
                    {
                        MontoMovimientoTXT.Focus();
                        throw new DatosInvalidosException("El campo Monto no puede estar vacío.");
                    }

                    if (int.Parse(MontoMovimientoTXT.Text) <= 0)
                    {
                        MontoMovimientoTXT.Focus();
                        throw new MontoNegativoException("El campo Monto no acepta valores negativos.");
                    }

                    if (DescripcionMovimientoTXT.Text == string.Empty)
                    {
                        DescripcionMovimientoTXT.Focus();
                        throw new DatosInvalidosException("El campo Descripcion no puede estar vacío.");
                    }

                    //Creacion del objeto Movimiento con los nuevos datos
                    Movimiento movimiento = new Movimiento
                    {
                        Monto = decimal.Parse(MontoMovimientoTXT.Text.Trim()),
                        Tipo = TipoMovimientoCMB.SelectedItem.ToString(),
                        Descripcion = DescripcionMovimientoTXT.Text.Trim(),
                        Fecha = DateOnly.FromDateTime(FechaMovimientoDTP.Value),
                        CuentaCorrienteId = (int)CuentaCMB.SelectedValue
                    };

                    //actualizacion del movimiento
                    string mensajeResultado = Controladora.Controladora.Instancia.ModificarMovimiento(movimiento, movimientoID);
                    MessageBox.Show(mensajeResultado, "Resultado de la Operacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // actualiza el saldo de la cuenta
                    Controladora.Controladora.Instancia.ActualizarSaldoCuenta(cuentaID);

                    MontoMovimientoTXT.Clear();
                    DescripcionMovimientoTXT.Clear();

                    //actualiza la interfaz visual
                    ActualizarDGVCuentas();
                    ActualizarDGVMovimientos();
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(ex.Message, "Error: Datos Invalidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
