namespace EjerciciosBackendTraining.Controllers.Models
{
    public class ExcepcionPersonalizada : Exception
    {
        public ExcepcionPersonalizada(string mensaje) : base(mensaje) { }
        public ExcepcionPersonalizada(string mensaje, Exception innerException)
            : base(mensaje, innerException) { }
    }
}
