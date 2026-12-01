using System;
using System.Windows.Forms;
using System.Net.Http;
using Clicker.Services;

namespace Clicker.Forms
{
    public partial class FrmAnadirUsuario : Form
    {
        private UsuarioService usuarioService = new UsuarioService();

        public FrmAnadirUsuario()
        {
            InitializeComponent();
        }

        // Botón Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Botón Crear Usuario
        private async void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            string password = txtContrasena.Text;

            // Comprobar campos vacíos
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Debes introducir un usuario y una contraseña.",
                    "Campos obligatorios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                btnCrearUsuario.Enabled = false;

                // Crear usuario mediante la API
                await usuarioService.CrearUsuarioAsync(username, password);

                MessageBox.Show(
                    "Usuario creado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al crear el usuario",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error inesperado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnCrearUsuario.Enabled = true;
            }
        }
    }
}