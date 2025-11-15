using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IvanDefinitivo.models
{
    public class Partido
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Deporte { get; set; }
        public DateTime FechaHora { get; set; }
        public string Lugar { get; set; }
        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }
        public int MaxJugadores { get; set; }
        public int CreadorId { get; set; }
        public string Estado { get; set; }
        public int ParticipantesActuales { get; set; }
    }

    public class Participante
    {
        public int Id { get; set; }
        public int PartidoId { get; set; }
        public int UsuarioId { get; set; }
        public string Estado { get; set; }
        public string NombreUsuario { get; set; }
    }

}
