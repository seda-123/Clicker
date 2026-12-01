
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows.Forms;
using Clicker.Models;
using Clicker.Services;
using Clicker.Forms;
using System.Threading.Tasks;

namespace Clicker.UserControls
{
    public partial class UcUsuarios : UserControl
    {
        private UsuarioService usuarioService = new UsuarioService();
        private GameService gameService = new GameService();

        public UcUsuarios()
        {
            InitializeComponent();

            this.Load += UcUsuarios_Load;
        }

        public async void UcUsuarios_Load(object sender, EventArgs e)
        {
            await CargarUsuariosAsync();
        }

        private async Task CargarUsuariosAsync()
        {
            try
            {
                // Obtenemos todos los usuarios
                List<Usuario> usuarios =
                    await usuarioService.ObtenerUsuariosAsync();

                // Configuramos la tabla
                ConfigurarTabla();

                // Recorremos los usuarios
                foreach (Usuario usuario in usuarios)
                {
                    string fechaCreacion = "—";

                    try
                    {
                        Game partida =
                            await gameService.ObtenerPartidaAsync(usuario.IdUser);

                        if (partida != null)
                        {
                            fechaCreacion =
                                partida.StartDate.ToString("dd/MM/yyyy");
                        }
                    }
                    catch (HttpRequestException)
                    {
                    }

                    // Añadimos los datos a la tabla
                    dgvUsuarios.Rows.Add(
                        usuario.UserName,
                        fechaCreacion,
                        usuario.Rol
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener los usuarios: " + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigurarTabla()
        {
            dgvUsuarios.Rows.Clear();
            dgvUsuarios.Columns.Clear();

            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;

            dgvUsuarios.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsuarios.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // USUARIO
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUsuario",
                HeaderText = "USUARIO"
            });

            // FECHA DE CREACIÓN
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "FECHA DE CREACIÓN"
            });

            // ROL
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRol",
                HeaderText = "ROL"
            });
        }

        // Eventos generados por el Designer
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void DescriptionLabel_Click(object sender, EventArgs e)
        {
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private async void AnadirAlumnoButton_Click(object sender, EventArgs e)
        {
            using (FrmAnadirUsuario formulario = new FrmAnadirUsuario())
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    // Volver a cargar los usuarios
                    dgvUsuarios.Rows.Clear();

                    await CargarUsuariosAsync();
                }
            }
        }

        private void EliminarUsuarioButton_Click(object sender, EventArgs e)
        {
            
        }
    }
}
