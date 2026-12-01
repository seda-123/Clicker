using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Forms;

namespace Clicker
{
    public partial class registre : Form
    {
        public registre()
        {
            InitializeComponent();
        }

        private void registre_Load(object sender, EventArgs e)
        {

        }

        private void Nom_Click(object sender, EventArgs e)
        {

        }
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5141/")
        };
        private async void inici_sessio_Click(object sender, EventArgs e)
        {
            string usuari = textBoxNOM.Text.Trim();
            string contrasenya = textBoxContra.Text;
            string repetirContrasenya = textBoxRepiteContra.Text;

            // 1. Validaciones en cliente antes de llamar a la API
            if (string.IsNullOrWhiteSpace(usuari) ||
                string.IsNullOrWhiteSpace(contrasenya) ||
                string.IsNullOrWhiteSpace(repetirContrasenya))
            {
                MessageBox.Show("Tienes que llenar todos los campos.", "Campos vacíos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (contrasenya.Length < 8)
            {
                MessageBox.Show("La contraseña tiene que tener al menos 8 caracteres.", "Contraseña muy corta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (contrasenya != repetirContrasenya)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            inici_sessio.Enabled = false;

            try
            {
                var request = new LoginRequestDto
                {
                    user_name = usuari,
                    password = contrasenya
                };

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/User/registerAdmin", request);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Usuario registrado correctamente. Ya puedes iniciar sesión.", "Registro completado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    inici_sesio login = new inici_sesio();
                    login.FormClosed += (s, args) => Application.Exit();
                    login.Show();
                    this.Hide();
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Este nombre de usuario ya está registrado. Elige otro.", "Usuario existente",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("No se pudo completar el registro.", "Error",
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
                inici_sessio.Enabled = true;
            }
        }
    }
}
