using IvanDefinitivo.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace IvanDefinitivo
{
    public partial class LandingPage : Window
    {
        private DatabaseManager dbManager = new DatabaseManager();
        private Usuario usuarioLogueado;

        public LandingPage(Usuario usuario)
        {
            InitializeComponent();
            this.usuarioLogueado = usuario;
            CargarPartidos();
        }

        private void CargarPartidos()
        {
            // Usar valores por defecto si la latitud/longitud es nula
            decimal latitud = usuarioLogueado.Latitud ?? 42.812748m;
            decimal longitud = usuarioLogueado.Longitud ?? -1.642645m;

            var partidos = dbManager.ObtenerPartidosCercanos(latitud, longitud);
            lstPartidos.ItemsSource = partidos;
        }

        private void BtnUnirse_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int partidoId = (int)btn.Tag;
            bool exito = dbManager.UnirseAPartido(partidoId, usuarioLogueado.Id);
            if (exito)
            {
                MessageBox.Show("¡Te has unido al partido!");
                CargarPartidos(); // Refrescar lista inmediatamente
            }
            else
            {
                MessageBox.Show("No se pudo unir al partido.");
            }
        }

        private void BtnVerDetalles_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int partidoId = (int)btn.Tag;
            var detalles = new PartidoDetallesWindow(partidoId, usuarioLogueado);
            detalles.Show();
        }

        private void BtnCrearPartido_Click(object sender, RoutedEventArgs e)
        {
            var crearPartido = new CrearPartidoWindow(usuarioLogueado, () => CargarPartidos());
            crearPartido.Show();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginPage();
            login.Show();
            this.Close();
        }
    }
}