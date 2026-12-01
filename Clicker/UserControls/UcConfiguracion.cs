using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Forms;

namespace Clicker.UserControls
{
    public partial class UcConfiguracion : UserControl
    {

        public UcConfiguracion()
        {
            InitializeComponent();
            CargarDatosUsuario();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void UcConfiguracion_Load(object sender, EventArgs e)
        {

        }

        private void CargarDatosUsuario()
        {
            nomUsuari.Text = SesionActual.UserName;
            rolUsuari.Text = SesionActual.Rol;
            idUsuari.Text = SesionActual.IdUser.ToString();
            contraUsuari.Text = SesionActual.Password;
        }

        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5141/")
        };

        private async void CambiarContra_Click(object sender, EventArgs e)
        {

            string actual = ContraActual.Text;
            string nova = ContraNueva.Text;
            string repetirNova = RepeatContraNueva.Text;
            if (string.IsNullOrWhiteSpace(actual) ||
                string.IsNullOrWhiteSpace(nova) ||
                string.IsNullOrWhiteSpace(repetirNova))
            {
                MessageBox.Show("tienes que llenar todos los campos.", "campos vacios",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nova.Length < 8)
            {
                MessageBox.Show("la contraseña tiene que tener al menos 8 caracteres.", "Contraseña muy corta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nova != repetirNova)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CambiarContra.Enabled = false;

            try
            {
                var request = new ChangePasswordRequestDto
                {
                    id_user = SesionActual.IdUser,
                    current_password = actual,
                    new_password = nova
                };

                HttpResponseMessage response = await _httpClient.PutAsJsonAsync("api/User/cambiarPassword", request);

                if (response.IsSuccessStatusCode)
                {
                    // Actualitzem la sessió i el Label de dalt en pantalla
                    SesionActual.Password = nova;
                    contraUsuari.Text = nova;

                    // Netegem els camps de text
                    ContraActual.Clear();
                    ContraNueva.Clear();
                    RepeatContraNueva.Clear();

                    MessageBox.Show("Contraseña actualizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("la contraseña actual no es correcta.", "Error de autenticación",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la contraseña.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión con la API:\n{ex.Message}", "Error de conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CambiarContra.Enabled = true;
            }
        }

        private void CambiarContra_Click_1(object sender, EventArgs e)
        {

        }
    }

    public class ChangePasswordRequestDto
    {
        public byte id_user { get; set; }
        public string current_password { get; set; } = string.Empty;
        public string new_password { get; set; } = string.Empty;
    }
}

