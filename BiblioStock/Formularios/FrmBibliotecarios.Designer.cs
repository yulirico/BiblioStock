
namespace BiblioStock.Formularios
{
    partial class FrmBibliotecarios
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblIdentificacion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.Label lblBuscar;

        private System.Windows.Forms.TextBox txtIdentificacion;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.TextBox txtBuscar;

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;

        private System.Windows.Forms.DataGridView dgvBibliotecarios;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblIdentificacion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();

            this.txtIdentificacion = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();

            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();

            this.dgvBibliotecarios = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBibliotecarios)).BeginInit();
            this.SuspendLayout();

            // FORMULARIO
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1050, 700);
            this.Name = "FrmBibliotecarios";
            this.Text = "Gestion de bibliotecarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // TITULO
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Size = new System.Drawing.Size(950, 45);
            this.lblTitulo.Text = "GESTION DE BIBLIOTECARIOS";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(35, 50, 75);

            // IDENTIFICACION
            this.lblIdentificacion.Location = new System.Drawing.Point(35, 90);
            this.lblIdentificacion.Size = new System.Drawing.Size(180, 23);
            this.lblIdentificacion.Text = "Identificacion:";
            this.lblIdentificacion.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtIdentificacion.Location = new System.Drawing.Point(35, 115);
            this.txtIdentificacion.Size = new System.Drawing.Size(300, 27);
            this.txtIdentificacion.Font = new System.Drawing.Font("Segoe UI", 10F);

            // NOMBRE
            this.lblNombre.Location = new System.Drawing.Point(390, 90);
            this.lblNombre.Size = new System.Drawing.Size(180, 23);
            this.lblNombre.Text = "Nombre completo:";
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtNombre.Location = new System.Drawing.Point(390, 115);
            this.txtNombre.Size = new System.Drawing.Size(300, 27);
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);

            // CORREO
            this.lblCorreo.Location = new System.Drawing.Point(35, 165);
            this.lblCorreo.Size = new System.Drawing.Size(180, 23);
            this.lblCorreo.Text = "Correo electronico:";
            this.lblCorreo.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtCorreo.Location = new System.Drawing.Point(35, 190);
            this.txtCorreo.Size = new System.Drawing.Size(300, 27);
            this.txtCorreo.Font = new System.Drawing.Font("Segoe UI", 10F);

            // USUARIO
            this.lblUsuario.Location = new System.Drawing.Point(390, 165);
            this.lblUsuario.Size = new System.Drawing.Size(180, 23);
            this.lblUsuario.Text = "Nombre de usuario:";
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtUsuario.Location = new System.Drawing.Point(390, 190);
            this.txtUsuario.Size = new System.Drawing.Size(300, 27);
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);

            // CONTRASENA
            this.lblContrasena.Location = new System.Drawing.Point(35, 240);
            this.lblContrasena.Size = new System.Drawing.Size(180, 23);
            this.lblContrasena.Text = "Contrasena:";
            this.lblContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtContrasena.Location = new System.Drawing.Point(35, 265);
            this.txtContrasena.Size = new System.Drawing.Size(300, 27);
            this.txtContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContrasena.UseSystemPasswordChar = true;

            // BOTON REGISTRAR
            this.btnRegistrar.Location = new System.Drawing.Point(390, 260);
            this.btnRegistrar.Size = new System.Drawing.Size(125, 38);
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // BOTON ACTUALIZAR
            this.btnActualizar.Location = new System.Drawing.Point(525, 260);
            this.btnActualizar.Size = new System.Drawing.Size(125, 38);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // BOTON ELIMINAR
            this.btnEliminar.Location = new System.Drawing.Point(660, 260);
            this.btnEliminar.Size = new System.Drawing.Size(125, 38);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // BOTON LIMPIAR
            this.btnLimpiar.Location = new System.Drawing.Point(795, 260);
            this.btnLimpiar.Size = new System.Drawing.Size(125, 38);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // BUSCAR
            this.lblBuscar.Location = new System.Drawing.Point(35, 330);
            this.lblBuscar.Size = new System.Drawing.Size(250, 23);
            this.lblBuscar.Text = "Buscar por identificacion:";
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtBuscar.Location = new System.Drawing.Point(260, 325);
            this.txtBuscar.Size = new System.Drawing.Size(300, 27);
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);

            // BOTON BUSCAR
            this.btnBuscar.Location = new System.Drawing.Point(575, 320);
            this.btnBuscar.Size = new System.Drawing.Size(125, 38);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // TABLA
            this.dgvBibliotecarios.Location = new System.Drawing.Point(35, 385);
            this.dgvBibliotecarios.Size = new System.Drawing.Size(950, 260);
            this.dgvBibliotecarios.ReadOnly = true;
            this.dgvBibliotecarios.AllowUserToAddRows = false;
            this.dgvBibliotecarios.AllowUserToDeleteRows = false;
            this.dgvBibliotecarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBibliotecarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBibliotecarios.MultiSelect = false;
            this.dgvBibliotecarios.BackgroundColor = System.Drawing.Color.White;
            this.dgvBibliotecarios.RowHeadersVisible = false;

            // AGREGAR CONTROLES
            this.Controls.Add(this.lblTitulo);

            this.Controls.Add(this.lblIdentificacion);
            this.Controls.Add(this.txtIdentificacion);

            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);

            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.txtCorreo);

            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.txtUsuario);

            this.Controls.Add(this.lblContrasena);
            this.Controls.Add(this.txtContrasena);

            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);

            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);

            this.Controls.Add(this.dgvBibliotecarios);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBibliotecarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
