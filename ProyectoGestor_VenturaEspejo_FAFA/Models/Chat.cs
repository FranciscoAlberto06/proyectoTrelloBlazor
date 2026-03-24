using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoGestor_VenturaEspejo_FAFA.Models
{
    public class Chat
    {

        public int Id { get; set; }
        public string Texto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int ProyectoId { get; set; } 
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } // Para mostrar quién escribe

    }
}
