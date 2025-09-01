namespace EjerciciosBackendTraining.Controllers.Models
{
    public interface ICalculadora
    {
        double Sumar(double a, double b);
        double Restar(double a, double b);
    }

    public class Calculadora : ICalculadora
    {
        public double Sumar(double a, double b) => a + b;
        public double Restar(double a, double b) => a - b;
    }

    public class OperacionRequest
    {
        public double A { get; set; }
        public double B { get; set; }
        public string? operacion { get; set; }
    }
}
