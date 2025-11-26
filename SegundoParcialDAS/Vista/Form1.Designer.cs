namespace Vista
{
    partial class Interfaz_principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ClienteNombreTXT = new TextBox();
            ClienteApellidoTXT = new TextBox();
            DNICLienteTXT = new TextBox();
            NroTelefonoClienteTXT = new TextBox();
            AgregarClienteBTN = new Button();
            BorrarClienteBTN = new Button();
            ModificarClienteBTN = new Button();
            ClientesDGV = new DataGridView();
            GestionClientes = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            GestionCuentas = new GroupBox();
            QuitarFiltro = new Button();
            FiltrarCuentasDGV = new Button();
            ClienteCMB = new ComboBox();
            label6 = new Label();
            label10 = new Label();
            CuentasDGV = new DataGridView();
            BorrarCuentaBTN = new Button();
            AgregarCuentaBTN = new Button();
            GestionMovimientos = new GroupBox();
            FechaMovimientoDTP = new DateTimePicker();
            label13 = new Label();
            TipoMovimientoCMB = new ComboBox();
            label9 = new Label();
            label11 = new Label();
            label12 = new Label();
            DescripcionMovimientoTXT = new TextBox();
            QuitarFiltroMovimientos = new Button();
            MontoMovimientoTXT = new TextBox();
            FiltrarMovimiento = new Button();
            CuentaCMB = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            MovimientosDGV = new DataGridView();
            BorrarMovimientos = new Button();
            AgregarMovimientoBTN = new Button();
            EditarMovimientoBTN = new Button();
            ((System.ComponentModel.ISupportInitialize)ClientesDGV).BeginInit();
            GestionClientes.SuspendLayout();
            GestionCuentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CuentasDGV).BeginInit();
            GestionMovimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MovimientosDGV).BeginInit();
            SuspendLayout();
            // 
            // ClienteNombreTXT
            // 
            ClienteNombreTXT.Location = new Point(10, 40);
            ClienteNombreTXT.Name = "ClienteNombreTXT";
            ClienteNombreTXT.Size = new Size(168, 23);
            ClienteNombreTXT.TabIndex = 0;
            // 
            // ClienteApellidoTXT
            // 
            ClienteApellidoTXT.Location = new Point(10, 84);
            ClienteApellidoTXT.Name = "ClienteApellidoTXT";
            ClienteApellidoTXT.Size = new Size(168, 23);
            ClienteApellidoTXT.TabIndex = 1;
            // 
            // DNICLienteTXT
            // 
            DNICLienteTXT.Location = new Point(10, 131);
            DNICLienteTXT.Name = "DNICLienteTXT";
            DNICLienteTXT.Size = new Size(168, 23);
            DNICLienteTXT.TabIndex = 2;
            // 
            // NroTelefonoClienteTXT
            // 
            NroTelefonoClienteTXT.Location = new Point(10, 175);
            NroTelefonoClienteTXT.Name = "NroTelefonoClienteTXT";
            NroTelefonoClienteTXT.Size = new Size(168, 23);
            NroTelefonoClienteTXT.TabIndex = 3;
            // 
            // AgregarClienteBTN
            // 
            AgregarClienteBTN.Location = new Point(10, 204);
            AgregarClienteBTN.Name = "AgregarClienteBTN";
            AgregarClienteBTN.Size = new Size(168, 41);
            AgregarClienteBTN.TabIndex = 4;
            AgregarClienteBTN.Text = "Agregar Cliente";
            AgregarClienteBTN.UseVisualStyleBackColor = true;
            AgregarClienteBTN.Click += AgregarClienteBTN_Click;
            // 
            // BorrarClienteBTN
            // 
            BorrarClienteBTN.Location = new Point(10, 300);
            BorrarClienteBTN.Name = "BorrarClienteBTN";
            BorrarClienteBTN.Size = new Size(168, 41);
            BorrarClienteBTN.TabIndex = 5;
            BorrarClienteBTN.Text = "Borrar Cliente";
            BorrarClienteBTN.UseVisualStyleBackColor = true;
            BorrarClienteBTN.Click += BorrarClienteBTN_Click;
            // 
            // ModificarClienteBTN
            // 
            ModificarClienteBTN.Location = new Point(10, 251);
            ModificarClienteBTN.Name = "ModificarClienteBTN";
            ModificarClienteBTN.Size = new Size(168, 43);
            ModificarClienteBTN.TabIndex = 6;
            ModificarClienteBTN.Text = "Modificar Cliente";
            ModificarClienteBTN.UseVisualStyleBackColor = true;
            ModificarClienteBTN.Click += ModificarClienteBTN_Click;
            // 
            // ClientesDGV
            // 
            ClientesDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ClientesDGV.Location = new Point(184, 22);
            ClientesDGV.Name = "ClientesDGV";
            ClientesDGV.Size = new Size(456, 319);
            ClientesDGV.TabIndex = 7;
            // 
            // GestionClientes
            // 
            GestionClientes.Controls.Add(label5);
            GestionClientes.Controls.Add(label4);
            GestionClientes.Controls.Add(label3);
            GestionClientes.Controls.Add(label2);
            GestionClientes.Controls.Add(label1);
            GestionClientes.Controls.Add(ClientesDGV);
            GestionClientes.Controls.Add(ClienteNombreTXT);
            GestionClientes.Controls.Add(ModificarClienteBTN);
            GestionClientes.Controls.Add(ClienteApellidoTXT);
            GestionClientes.Controls.Add(BorrarClienteBTN);
            GestionClientes.Controls.Add(DNICLienteTXT);
            GestionClientes.Controls.Add(AgregarClienteBTN);
            GestionClientes.Controls.Add(NroTelefonoClienteTXT);
            GestionClientes.Location = new Point(12, 12);
            GestionClientes.Name = "GestionClientes";
            GestionClientes.Size = new Size(646, 380);
            GestionClientes.TabIndex = 8;
            GestionClientes.TabStop = false;
            GestionClientes.Text = "Gestion de los Clientes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 353);
            label5.Name = "label5";
            label5.Size = new Size(263, 15);
            label5.TabIndex = 11;
            label5.Text = "Para borrar o eliminar seleccione una fila del dgv";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 157);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 10;
            label4.Text = "Nro De Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 113);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 9;
            label3.Text = "DNI:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 66);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 9;
            label2.Text = "Apellido:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 22);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 8;
            label1.Text = "Nombre:";
            // 
            // GestionCuentas
            // 
            GestionCuentas.Controls.Add(QuitarFiltro);
            GestionCuentas.Controls.Add(FiltrarCuentasDGV);
            GestionCuentas.Controls.Add(ClienteCMB);
            GestionCuentas.Controls.Add(label6);
            GestionCuentas.Controls.Add(label10);
            GestionCuentas.Controls.Add(CuentasDGV);
            GestionCuentas.Controls.Add(BorrarCuentaBTN);
            GestionCuentas.Controls.Add(AgregarCuentaBTN);
            GestionCuentas.Location = new Point(664, 12);
            GestionCuentas.Name = "GestionCuentas";
            GestionCuentas.Size = new Size(646, 380);
            GestionCuentas.TabIndex = 9;
            GestionCuentas.TabStop = false;
            GestionCuentas.Text = "Gestion de las Cuentas";
            // 
            // QuitarFiltro
            // 
            QuitarFiltro.Location = new Point(6, 217);
            QuitarFiltro.Name = "QuitarFiltro";
            QuitarFiltro.Size = new Size(168, 43);
            QuitarFiltro.TabIndex = 13;
            QuitarFiltro.Text = "Ver Todas Las Cuentas";
            QuitarFiltro.UseVisualStyleBackColor = true;
            QuitarFiltro.Click += QuitarFiltro_Click;
            // 
            // FiltrarCuentasDGV
            // 
            FiltrarCuentasDGV.Location = new Point(6, 168);
            FiltrarCuentasDGV.Name = "FiltrarCuentasDGV";
            FiltrarCuentasDGV.Size = new Size(168, 43);
            FiltrarCuentasDGV.TabIndex = 10;
            FiltrarCuentasDGV.Text = "Filtrar Cuentas";
            FiltrarCuentasDGV.UseVisualStyleBackColor = true;
            FiltrarCuentasDGV.Click += FiltrarCuentasDGV_Click;
            // 
            // ClienteCMB
            // 
            ClienteCMB.DropDownStyle = ComboBoxStyle.DropDownList;
            ClienteCMB.FormattingEnabled = true;
            ClienteCMB.Location = new Point(10, 40);
            ClienteCMB.Name = "ClienteCMB";
            ClienteCMB.Size = new Size(164, 23);
            ClienteCMB.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 353);
            label6.Name = "label6";
            label6.Size = new Size(487, 15);
            label6.TabIndex = 11;
            label6.Text = "Para borrar o eliminar, porfavor seleccione una fila del dgv, para filtrar seleccione un cliente";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(10, 22);
            label10.Name = "label10";
            label10.Size = new Size(84, 15);
            label10.TabIndex = 8;
            label10.Text = "Cliente Titular:";
            // 
            // CuentasDGV
            // 
            CuentasDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CuentasDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CuentasDGV.Location = new Point(184, 22);
            CuentasDGV.Name = "CuentasDGV";
            CuentasDGV.Size = new Size(456, 319);
            CuentasDGV.TabIndex = 7;
            // 
            // BorrarCuentaBTN
            // 
            BorrarCuentaBTN.Location = new Point(6, 121);
            BorrarCuentaBTN.Name = "BorrarCuentaBTN";
            BorrarCuentaBTN.Size = new Size(168, 41);
            BorrarCuentaBTN.TabIndex = 5;
            BorrarCuentaBTN.Text = "Borrar Cuenta";
            BorrarCuentaBTN.UseVisualStyleBackColor = true;
            BorrarCuentaBTN.Click += BorrarCuentaBTN_Click;
            // 
            // AgregarCuentaBTN
            // 
            AgregarCuentaBTN.Location = new Point(6, 74);
            AgregarCuentaBTN.Name = "AgregarCuentaBTN";
            AgregarCuentaBTN.Size = new Size(168, 41);
            AgregarCuentaBTN.TabIndex = 4;
            AgregarCuentaBTN.Text = "Agregar Cuenta";
            AgregarCuentaBTN.UseVisualStyleBackColor = true;
            AgregarCuentaBTN.Click += AgregarCuentaBTN_Click;
            // 
            // GestionMovimientos
            // 
            GestionMovimientos.Controls.Add(EditarMovimientoBTN);
            GestionMovimientos.Controls.Add(FechaMovimientoDTP);
            GestionMovimientos.Controls.Add(label13);
            GestionMovimientos.Controls.Add(TipoMovimientoCMB);
            GestionMovimientos.Controls.Add(label9);
            GestionMovimientos.Controls.Add(label11);
            GestionMovimientos.Controls.Add(label12);
            GestionMovimientos.Controls.Add(DescripcionMovimientoTXT);
            GestionMovimientos.Controls.Add(QuitarFiltroMovimientos);
            GestionMovimientos.Controls.Add(MontoMovimientoTXT);
            GestionMovimientos.Controls.Add(FiltrarMovimiento);
            GestionMovimientos.Controls.Add(CuentaCMB);
            GestionMovimientos.Controls.Add(label7);
            GestionMovimientos.Controls.Add(label8);
            GestionMovimientos.Controls.Add(MovimientosDGV);
            GestionMovimientos.Controls.Add(BorrarMovimientos);
            GestionMovimientos.Controls.Add(AgregarMovimientoBTN);
            GestionMovimientos.Location = new Point(12, 398);
            GestionMovimientos.Name = "GestionMovimientos";
            GestionMovimientos.Size = new Size(1298, 380);
            GestionMovimientos.TabIndex = 10;
            GestionMovimientos.TabStop = false;
            GestionMovimientos.Text = "Gestion de los Movimientos";
            // 
            // FechaMovimientoDTP
            // 
            FechaMovimientoDTP.Location = new Point(10, 219);
            FechaMovimientoDTP.Name = "FechaMovimientoDTP";
            FechaMovimientoDTP.Size = new Size(338, 23);
            FechaMovimientoDTP.TabIndex = 22;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(10, 201);
            label13.Name = "label13";
            label13.Size = new Size(41, 15);
            label13.TabIndex = 21;
            label13.Text = "Fecha:";
            // 
            // TipoMovimientoCMB
            // 
            TipoMovimientoCMB.DropDownStyle = ComboBoxStyle.DropDownList;
            TipoMovimientoCMB.FormattingEnabled = true;
            TipoMovimientoCMB.Location = new Point(10, 83);
            TipoMovimientoCMB.Name = "TipoMovimientoCMB";
            TipoMovimientoCMB.Size = new Size(338, 23);
            TipoMovimientoCMB.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 157);
            label9.Name = "label9";
            label9.Size = new Size(72, 15);
            label9.TabIndex = 19;
            label9.Text = "Descripcion:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(10, 65);
            label11.Name = "label11";
            label11.Size = new Size(118, 15);
            label11.TabIndex = 17;
            label11.Text = "Tipo de Movimiento:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(10, 113);
            label12.Name = "label12";
            label12.Size = new Size(46, 15);
            label12.TabIndex = 18;
            label12.Text = "Monto:";
            // 
            // DescripcionMovimientoTXT
            // 
            DescripcionMovimientoTXT.Location = new Point(10, 175);
            DescripcionMovimientoTXT.Name = "DescripcionMovimientoTXT";
            DescripcionMovimientoTXT.Size = new Size(338, 23);
            DescripcionMovimientoTXT.TabIndex = 15;
            // 
            // QuitarFiltroMovimientos
            // 
            QuitarFiltroMovimientos.Location = new Point(257, 307);
            QuitarFiltroMovimientos.Name = "QuitarFiltroMovimientos";
            QuitarFiltroMovimientos.Size = new Size(265, 43);
            QuitarFiltroMovimientos.TabIndex = 13;
            QuitarFiltroMovimientos.Text = "Ver Todos Los Movimientos";
            QuitarFiltroMovimientos.UseVisualStyleBackColor = true;
            QuitarFiltroMovimientos.Click += QuitarFiltroMovimientos_Click;
            // 
            // MontoMovimientoTXT
            // 
            MontoMovimientoTXT.Location = new Point(10, 131);
            MontoMovimientoTXT.Name = "MontoMovimientoTXT";
            MontoMovimientoTXT.Size = new Size(338, 23);
            MontoMovimientoTXT.TabIndex = 14;
            // 
            // FiltrarMovimiento
            // 
            FiltrarMovimiento.Location = new Point(6, 307);
            FiltrarMovimiento.Name = "FiltrarMovimiento";
            FiltrarMovimiento.Size = new Size(245, 43);
            FiltrarMovimiento.TabIndex = 10;
            FiltrarMovimiento.Text = "Filtrar Movimientos";
            FiltrarMovimiento.UseVisualStyleBackColor = true;
            FiltrarMovimiento.Click += FiltrarMovimiento_Click;
            // 
            // CuentaCMB
            // 
            CuentaCMB.DropDownStyle = ComboBoxStyle.DropDownList;
            CuentaCMB.FormattingEnabled = true;
            CuentaCMB.Location = new Point(10, 40);
            CuentaCMB.Name = "CuentaCMB";
            CuentaCMB.Size = new Size(338, 23);
            CuentaCMB.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 353);
            label7.Name = "label7";
            label7.Size = new Size(494, 15);
            label7.TabIndex = 11;
            label7.Text = "Para borrar o eliminar, porfavor seleccione una fila del dgv, para filtrar seleccione una cuenta";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(10, 22);
            label8.Name = "label8";
            label8.Size = new Size(62, 15);
            label8.TabIndex = 8;
            label8.Text = "ID Cuenta:";
            // 
            // MovimientosDGV
            // 
            MovimientosDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MovimientosDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            MovimientosDGV.Location = new Point(528, 22);
            MovimientosDGV.Name = "MovimientosDGV";
            MovimientosDGV.Size = new Size(764, 328);
            MovimientosDGV.TabIndex = 7;
            // 
            // BorrarMovimientos
            // 
            BorrarMovimientos.Location = new Point(180, 260);
            BorrarMovimientos.Name = "BorrarMovimientos";
            BorrarMovimientos.Size = new Size(168, 41);
            BorrarMovimientos.TabIndex = 5;
            BorrarMovimientos.Text = "Borrar Movimiento";
            BorrarMovimientos.UseVisualStyleBackColor = true;
            BorrarMovimientos.Click += BorrarMovimientos_Click;
            // 
            // AgregarMovimientoBTN
            // 
            AgregarMovimientoBTN.Location = new Point(6, 260);
            AgregarMovimientoBTN.Name = "AgregarMovimientoBTN";
            AgregarMovimientoBTN.Size = new Size(168, 41);
            AgregarMovimientoBTN.TabIndex = 4;
            AgregarMovimientoBTN.Text = "Agregar Movimiento";
            AgregarMovimientoBTN.UseVisualStyleBackColor = true;
            AgregarMovimientoBTN.Click += AgregarMovimientoBTN_Click;
            // 
            // EditarMovimientoBTN
            // 
            EditarMovimientoBTN.Location = new Point(354, 260);
            EditarMovimientoBTN.Name = "EditarMovimientoBTN";
            EditarMovimientoBTN.Size = new Size(168, 41);
            EditarMovimientoBTN.TabIndex = 23;
            EditarMovimientoBTN.Text = "Editar Movimiento";
            EditarMovimientoBTN.UseVisualStyleBackColor = true;
            EditarMovimientoBTN.Click += EditarMovimientoBTN_Click;
            // 
            // Interfaz_principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1325, 794);
            Controls.Add(GestionMovimientos);
            Controls.Add(GestionCuentas);
            Controls.Add(GestionClientes);
            Name = "Interfaz_principal";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)ClientesDGV).EndInit();
            GestionClientes.ResumeLayout(false);
            GestionClientes.PerformLayout();
            GestionCuentas.ResumeLayout(false);
            GestionCuentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CuentasDGV).EndInit();
            GestionMovimientos.ResumeLayout(false);
            GestionMovimientos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MovimientosDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox ClienteNombreTXT;
        private TextBox ClienteApellidoTXT;
        private TextBox DNICLienteTXT;
        private TextBox NroTelefonoClienteTXT;
        private Button AgregarClienteBTN;
        private Button BorrarClienteBTN;
        private Button ModificarClienteBTN;
        private DataGridView ClientesDGV;
        private GroupBox GestionClientes;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label5;
        private GroupBox GestionCuentas;
        private Label label6;
        private Label label10;
        private DataGridView CuentasDGV;
        private Button BorrarCuentaBTN;
        private Button AgregarCuentaBTN;
        private ComboBox ClienteCMB;
        private Button FiltrarCuentasDGV;
        private Button QuitarFiltro;
        private GroupBox GestionMovimientos;
        private Button QuitarFiltroMovimientos;
        private Button FiltrarMovimiento;
        private ComboBox CuentaCMB;
        private Label label7;
        private Label label8;
        private DataGridView MovimientosDGV;
        private Button BorrarMovimientos;
        private Button AgregarMovimientoBTN;
        private Label label9;
        private Label label11;
        private Label label12;
        private TextBox MontoMovimientoTXT;
        private TextBox DescripcionMovimientoTXT;
        private Label label13;
        private ComboBox TipoMovimientoCMB;
        private DateTimePicker FechaMovimientoDTP;
        private Button EditarMovimientoBTN;
    }
}
