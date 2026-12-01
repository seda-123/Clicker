using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace Clicker
{
    public partial class inici_sesio : Form
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5141/")
        };

        public inici_sesio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void inici_sessio_Click(object sender, EventArgs e)
        {
            string usuari = txtUsuari.Text.Trim();
            string contrasenya = txtContrasenya.Text;

            if (string.IsNullOrWhiteSpace(usuari) || string.IsNullOrWhiteSpace(contrasenya))
            {
                MessageBox.Show("Introdueix l'usuari i la contrasenya.", "Camps buits",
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

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/User/loginAdmin", request);

                if (response.IsSuccessStatusCode)
                {
                    var adminUser = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

                    if (adminUser != null)
                    {
                        SesionActual.IdUser = adminUser.id_user;
                        SesionActual.UserName = adminUser.user_name;
                        SesionActual.Rol = adminUser.rol;
                        SesionActual.Password = contrasenya;
                    }

                    FormInicio inici = new FormInicio();
                    inici.FormClosed += (s, args) => Application.Exit();
                    inici.Show();
                    this.Hide();
                }
                else if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Aquest usuari existeix, però no té rol d'administrador.", "Accés denegat",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show("Usuari o contrasenya incorrectes.", "Error d'autenticació",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de connexió amb l'API:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                inici_sessio.Enabled = true;
            }
        }

        private void registrat_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            registre registro = new registre();

            registro.FormClosed += (s, args) => Application.Exit();

            registro.Show();

            this.Hide();
        }
    }

    public class LoginRequestDto
    {
        public string user_name { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public byte id_user { get; set; }
        public string user_name { get; set; } = string.Empty;
        public string rol { get; set; } = string.Empty;
    }
}