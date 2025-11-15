using IvanDefinitivo.models;
using System;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;

namespace IvanDefinitivo
{
    public partial class LoginPage : Window
    {
        private DatabaseManager dbManager = new DatabaseManager();

        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Por favor, complete todos los campos";
                return;
            }

            if (dbManager.ValidarCredenciales(usuario, password))
            {
                // Obtener el usuario completo de la base de datos
                Usuario usuarioLogueado = dbManager.ObtenerUsuario(usuario);
                if (usuarioLogueado != null)
                {
                    LandingPage landing = new LandingPage(usuarioLogueado);
                    landing.Show();
                    this.Close();
                }
                else
                {
                    lblError.Text = "Error al cargar los datos del usuario";
                }
            }
            else
            {
                lblError.Text = "Credenciales incorrectas";
            }
        }
    }
}