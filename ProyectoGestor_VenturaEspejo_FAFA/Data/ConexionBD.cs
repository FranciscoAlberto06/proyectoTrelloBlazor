using Microsoft.EntityFrameworkCore;
using ProyectoGestor_VenturaEspejo_FAFA.Models;

namespace ProyectoGestor_VenturaEspejo_FAFA.Data
{
    public class ConexionBD : DbContext
    {

        public ConexionBD(DbContextOptions<ConexionBD> options) : base(options)
        {
        }

        // Crea la columna Tarjetas en la base de datos, y se conecta con el modelo Tarjeta.cs
        public DbSet<Tarjeta> Tarjetas { get; set; }

        // Crea la columna Usuarios en la base de datos, y se conecta con el modelo Usuario.cs
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Proyecto> Proyectos { get; set; }

        public DbSet<Columna> Columnas { get; set; }

        public DbSet<Chat> Chats { get; set; }



    }
}
