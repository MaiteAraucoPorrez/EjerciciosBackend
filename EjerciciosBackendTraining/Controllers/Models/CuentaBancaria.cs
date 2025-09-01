namespace EjerciciosBackendTraining.Controllers.Models
{
    public class CuentaBancaria
    {
        private decimal _saldo;
        public string NumeroCuenta { get; private set; }

        public decimal Saldo
        {
            get => _saldo;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("El saldo no puede ser negativo");
                _saldo = value;
            }
        }

        public CuentaBancaria(string numeroCuenta)
        {
            NumeroCuenta = numeroCuenta;
            _saldo = 0;
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero");

            Saldo += monto;
        }
    }

    public class DepositoRequest
    {
        public decimal monto { get; set; }
    }
}
