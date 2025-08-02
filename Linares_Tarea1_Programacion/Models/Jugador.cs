using System.ComponentModel.DataAnnotations;

namespace Linares_Tarea1_Programacion.Models
{
    public class Jugador
    {
        public string Nombre { get; set; }
        public int? Edad { get; set; }
        public string FrecuenciaDeJuego { get; set; }
        public int? AnosDeJuego { get; set; }
    }
}