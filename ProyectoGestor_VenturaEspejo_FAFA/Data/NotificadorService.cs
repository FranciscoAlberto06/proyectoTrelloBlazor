namespace ProyectoGestor_VenturaEspejo_FAFA.Data
{
    public class NotificadorService
    {

        public event Action? metodoCompartido;


        public void ActivarTodos()
        {
         
                metodoCompartido?.Invoke();
            
        }


    }
}
