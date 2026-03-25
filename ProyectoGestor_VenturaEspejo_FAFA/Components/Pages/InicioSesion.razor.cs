using ProyectoGestor_VenturaEspejo_FAFA.Data;
using ProyectoGestor_VenturaEspejo_FAFA.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Web;


namespace ProyectoGestor_VenturaEspejo_FAFA.Components.Pages
{
    public partial class InicioSesion
    {

        // Variables de inicio de sesion
        private string email = "";
        private string password = "";
        private string mensajeError = "";

        private async void ValidarUsuario()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    throw new Exception("Por favor, ingresa tu correo y contraseña");
                }


                using (ConexionBD context = DbFactory.CreateDbContext())
                {
                    // Buscamos en SQL un usuario que coincida con las credenciales introducidas
                    Usuario encontrado = await context.Usuarios
                        .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

                    // Si encontramos un usuario, lo guardamos en la sesión y navegamos al Home
                    if (encontrado != null)
                    {
                        // Nos vamos al Home una vez logueados
                        Nav.NavigateTo($"/Proyectos/{encontrado.Id}");
                    }
                    else
                    {

                        throw new Exception("Correo o contraseña incorrectos");

                    }

                }
            }
            catch (Exception error)
            {
                mensajeError = error.Message;
                StateHasChanged(); // Actualizamos la interfaz para mostrar el mensaje de error
            }
        }

        private async void NavRegistrar()
        {
            Nav.NavigateTo("/Registro");
        }

        private async void CheckEnter(KeyboardEventArgs e)
        {
            if(e.Key == "Enter")
            {
                ValidarUsuario();
            }
        }

    }
}
