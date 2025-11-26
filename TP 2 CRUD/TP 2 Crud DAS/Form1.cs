using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TP_2_Crud_DAS.Models;

namespace TP_2_Crud_DAS
{
    public partial class GestionUsuarios : Form
    {
        CRUDEntities db = new CRUDEntities();

        public GestionUsuarios()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            var data = db.Crud.ToList();
            dgvDatos.DataSource = data;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtApellido.Text.Length <= 0 && txtNombre.Text.Length <= 0)
                {
                    MessageBox.Show("Por favor complete todos los campos");
                }
                else
                {
                    Crud nuevo = new Crud
                    {
                        Nombre = txtNombre.Text,
                        Apellido = txtApellido.Text
                    };

                    db.Crud.Add(nuevo);
                    db.SaveChanges();
                    CargarDatos();

                    txtNombre.Text = "";
                    txtApellido.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtApellido.Text.Length <= 0 && txtID.Text.Length <= 0 && txtNombre.Text.Length <= 0)
                {
                    MessageBox.Show("Por favor complete todos los campos");
                }
                else
                {
                    int id = int.Parse(txtID.Text);
                    var entidad = db.Crud.Find(id);

                    if (entidad != null)
                    {
                        entidad.Nombre = txtNombre.Text;
                        entidad.Apellido = txtApellido.Text;
                        db.SaveChanges();
                        CargarDatos();

                        txtID.Text = "";
                        txtNombre.Text = "";
                        txtApellido.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
           
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtID.Text.Length <= 0)
                {
                    MessageBox.Show("Por favor complete todos los campos");
                }
                else
                {
                    int id = int.Parse(txtID.Text);
                    var entidad = db.Crud.Find(id);

                    if (entidad != null)
                    {
                        db.Crud.Remove(entidad);
                        db.SaveChanges();
                        CargarDatos();

                        txtID.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
