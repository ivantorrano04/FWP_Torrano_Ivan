using IvanDefinitivo.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace IvanDefinitivo
{
    public partial class PartidoDetallesWindow : Window
    {
        private DatabaseManager dbManager = new DatabaseManager();
        private int partidoId;
        private Usuario usuario;

        public PartidoDetallesWindow(int partidoId, Usuario usuario)
        {
            InitializeComponent();
            this.partidoId = partidoId;
            this.usuario = usuario;
            CargarDetalles();
        }

        private void CargarDetalles()
        {
            var partido = dbManager.ObtenerPartidosCercanos(usuario.Latitud.Value, usuario.Longitud.Value)
                                  .FirstOrDefault(p => p.Id == partidoId);
            if (partido != null)
            {
                txtTitulo.Text = partido.Titulo;
                txtDeporte.Text = partido.Deporte;
                txtLugar.Text = partido.Lugar;
                txtFecha.Text = $"Fecha: {partido.FechaHora:dd/MM/yyyy HH:mm}";
                txtJugadores.Text = $"{partido.ParticipantesActuales}/{partido.MaxJugadores} jugadores";

                var participantes = dbManager.ObtenerParticipantes(partidoId);
                lstParticipantes.ItemsSource = participantes;
            }
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
