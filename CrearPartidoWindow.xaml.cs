using IvanDefinitivo.models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace IvanDefinitivo
{
    public partial class CrearPartidoWindow : Window
    {
        private Usuario usuario;
        private DatabaseManager dbManager = new DatabaseManager();
        private Action refrescarLista; // Delegado para refrescar la lista

        public CrearPartidoWindow(Usuario usuario, Action refrescarLista = null)
        {
            InitializeComponent();
            this.usuario = usuario;
            this.refrescarLista = refrescarLista;
        }

        private void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            string titulo = txtTitulo.Text;
            string lugar = txtLugar.Text;
            string deporte = (cbDeporte.SelectedItem as ComboBoxItem)?.Content.ToString();
            DateTime? fecha = dpFecha.SelectedDate;
            string horaStr = txtHora.Text;
            string minutosStr = txtMinutos.Text;

            if (string.IsNullOrEmpty(titulo) ||
                string.IsNullOrEmpty(lugar) ||
                string.IsNullOrEmpty(deporte) ||
                !fecha.HasValue ||
                string.IsNullOrEmpty(horaStr) ||
                string.IsNullOrEmpty(minutosStr))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (!int.TryParse(horaStr, out int hora) || hora < 0 || hora > 23)
            {
                MessageBox.Show("La hora debe ser un número entre 0 y 23.");
                return;
            }

            if (!int.TryParse(minutosStr, out int minutos) || minutos < 0 || minutos > 59)
            {
                MessageBox.Show("Los minutos deben ser un número entre 0 y 59.");
                return;
            }

            DateTime fechaHora = fecha.Value.AddHours(hora).AddMinutes(minutos);

            // Intentar crear el partido en la base de datos
            bool exito = dbManager.CrearPartido(titulo, deporte, fechaHora, lugar, usuario.Id);

            if (exito)
            {
                MessageBox.Show($"¡Partido creado!\n\nTítulo: {titulo}\nDeporte: {deporte}\nFecha: {fechaHora:dd/MM/yyyy HH:mm}\nLugar: {lugar}");

                // Llamar al delegado para refrescar la lista
                refrescarLista?.Invoke();

                this.Close();
            }
            else
            {
                MessageBox.Show("No se pudo crear el partido. Verifica la conexión a la base de datos.");
            }
        }
    }
}