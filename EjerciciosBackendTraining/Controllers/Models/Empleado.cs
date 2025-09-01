namespace EjerciciosBackendTraining.Controllers.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal Salario { get; set; }

        public virtual decimal CalcularSalario()
        {
            return Salario;
        }
    }

    public class EmpleadoRegular : Empleado
    {
        public int HorasExtra { get; set; }
        public virtual decimal CalcularSalario()
        {
            return Salario + (HorasExtra * 50); //50 por hora extra
        }
    }

    public class Gerente : Empleado
    {
        public decimal Bono { get; set; }
        public override decimal CalcularSalario()
        {
            return Salario + Bono;
        }
    }
}
