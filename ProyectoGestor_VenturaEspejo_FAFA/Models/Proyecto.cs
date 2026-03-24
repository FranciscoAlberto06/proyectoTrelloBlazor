using System.ComponentModel.DataAnnotations;

namespace ProyectoGestor_VenturaEspejo_FAFA.Models
{
    public class Proyecto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";

        public int UsuarioId { get; set; }
    }
}
