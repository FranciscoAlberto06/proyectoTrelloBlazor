using System.ComponentModel.DataAnnotations;

namespace ProyectoGestor_VenturaEspejo_FAFA.Models
{
    public class Columna
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int ProyectoId { get; set; }

        // Esta es la lista "dentro" del modelo
        public List<Tarjeta> ListaTarjetas { get; set; } = new List<Tarjeta>();
    }
}
