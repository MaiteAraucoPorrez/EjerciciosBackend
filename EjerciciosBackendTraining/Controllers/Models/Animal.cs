namespace EjerciciosBackendTraining.Controllers.Models
{
    public abstract class Animal
    {
        public string? Nombre { get; set; }
        public abstract string HacerSonido();
    }
    public class Perro : Animal
    {
        public override string HacerSonido() => "Guau guau";
    }

    public class Gato : Animal
    {
        public override string HacerSonido() => "Miau miau";
    }

    public class Vaca : Animal
    {
        public override string HacerSonido() => "Muuu";
    }

    public class AnimalRequest
    {
        public string? Nombre { get; set; }
        public string? Tipo { get; set; }
    }
}
