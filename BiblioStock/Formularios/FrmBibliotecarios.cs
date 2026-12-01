using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BiblioStock.Modelos;
using BiblioStock.Servicios;


namespace BiblioStock.Formularios
{
    public partial class FrmBibliotecarios : Form
    {
        private BibliotecarioServicio servicio;

        public FrmBibliotecarios()
        {
            InitializeComponent();

            servicio = new BibliotecarioServicio();

            btnRegistrar.Click += btnRegistrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvBibliotecarios.CellClick += dgvBibliotecarios_CellClick;

            CargarBibliotecarios();
        }

        private void CargarBibliotecarios()
        {
            List<Bibliotecario> lista =
                servicio.ObtenerBibliotecarios();

            dgvBibliotecarios.DataSource = null;
            dgvBibliotecarios.DataSource = lista;

            // OCULTAR LA CONTRASEÑA
            if (dgvBibliotecarios.Columns["Contrasena"] != null)
            {
                dgvBibliotecarios.Columns["Contrasena"].Visible = false;
            }
        }

        private Bibliotecario ObtenerDatosFormulario()
        {
            Bibliotecario bibliotecario = new Bibliotecario(
                txtIdentificacion.Text.Trim(),
                txtNombre.Text.Trim(),
                txtCorreo.Text.Trim(),
                txtUsuario.Text.Trim(),
                txtContrasena.Text.Trim()
            );

            return bibliotecario;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Bibliotecario bibliotecario = ObtenerDatosFormulario();

            string resultado =
                servicio.RegistrarBibliotecario(bibliotecario);

            MessageBox.Show(resultado);

            if (resultado == "Bibliotecario registrado correctamente.")
            {
                CargarBibliotecarios();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Bibliotecario bibliotecario = ObtenerDatosFormulario();

            string resultado =
                servicio.ActualizarBibliotecario(bibliotecario);

            MessageBox.Show(resultado);

            if (resultado == "Bibliotecario actualizado correctamente.")
            {
                CargarBibliotecarios();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string identificacion =
                txtIdentificacion.Text.Trim();

            if (string.IsNullOrWhiteSpace(identificacion))
            {
                MessageBox.Show("Seleccione un bibliotecario para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este bibliotecario?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                string resultado =
                    servicio.EliminarBibliotecario(identificacion);

                MessageBox.Show(resultado);

                if (resultado == "Bibliotecario eliminado correctamente.")
                {
                    CargarBibliotecarios();
                    LimpiarCampos();
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string identificacion = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(identificacion))
            {
                MessageBox.Show("Ingrese la identificacion del bibliotecario.");
                return;
            }

            Bibliotecario bibliotecario =
                servicio.BuscarBibliotecario(identificacion);

            if (bibliotecario == null)
            {
                MessageBox.Show("No se encontro el bibliotecario.");
                return;
            }

            MostrarDatos(bibliotecario);
        }

        private void dgvBibliotecarios_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Bibliotecario bibliotecario = dgvBibliotecarios.Rows[e.RowIndex].DataBoundItem as Bibliotecario;

                if (bibliotecario != null)
                {
                    MostrarDatos(bibliotecario);
                }
            }
        }

        // MOSTRAR DATOS EN LOS CAMPOS
        private void MostrarDatos(Bibliotecario bibliotecario)
        {
            txtIdentificacion.Text = bibliotecario.Identificacion;
            txtNombre.Text = bibliotecario.Nombre;
            txtCorreo.Text = bibliotecario.Correo;
            txtUsuario.Text = bibliotecario.Usuario;

            // La contraseña no se muestra en los campos.
            txtContrasena.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtCorreo.Clear();
            txtUsuario.Clear();
            txtContrasena.Clear();
            txtBuscar.Clear();

            txtIdentificacion.Focus();

            dgvBibliotecarios.ClearSelection();
        }
    }
}

