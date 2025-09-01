using EjerciciosBackendTraining.Controllers.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;
using System.Collections;

namespace EjerciciosBackendTraining.Controllers.Ejercicios
{
    [Route("api/[controller]")]
    [ApiController]
    public class EjerciciosBackendController : ControllerBase
    {

        #region 11. Clase Producto
        [HttpGet("productos")]
        public IActionResult ObtenerProductos()
        {
            var productos = new List<Producto>()
            {
                new Producto { Id = 1, Nombre = "Laptop", Precio = 1500.99m },
                new Producto { Id = 2, Nombre = "Smartphone", Precio = 799.99m },
                new Producto { Id = 3, Nombre = "Monitor", Precio = 299.99m }
            };
            return Ok(productos);
        }
        #endregion

        #region 12. Herencia: Empleado y Gerente
        [HttpGet("empleados")]
        public IActionResult ObtenerEmpleados()
        {
            var empleados = new List<Empleado>()
            {
                new EmpleadoRegular { Id = 1, Nombre = "Juan Perez", Salario = 3000.00M },
                new Gerente { Id = 2, Nombre = "Maria Gomez", Salario = 3500.00M },
                new EmpleadoRegular { Id = 3, Nombre = "Carlos Sanchez", Salario = 4000.00M }

            };

            var resultado = empleados.Select(e => new
            {
                e.Id,
                e.Nombre,
                Tipo = e.GetType().Name,
                SalarioTotal = e.CalcularSalario()
            });
            return Ok(empleados);
        }
        #endregion

        #region 13. Interfaces: ICalculadora
        [HttpPost("calcular")]
        public ActionResult<object> Calcular(OperacionRequest request)
        {
            try
            {
                ICalculadora calculadora = new Calculadora();

                var resultado = request.operacion.ToLower() switch
                {
                    "sumar" => calculadora.Sumar(request.A, request.B),
                    "restar" => calculadora.Restar(request.A, request.B),
                    _ => throw new ArgumentException("Operacion no valida")
                };

                return new { Resultado = resultado };
            }
            catch (ArgumentException error)
            {
                return BadRequest(new { Error = error.Message });
            }
        }
        #endregion

        #region 14. Polimorfismo: Animales
        [HttpPost("animal")]
        public ActionResult<object> HacerSonidoAnimal(AnimalRequest request)
        {
            try
            {
                Animal animal = request.Tipo.ToLower() switch
                {
                    "perro" => new Perro { Nombre = request.Nombre },
                    "gato" => new Gato { Nombre = request.Nombre },
                    "vaca" => new Vaca { Nombre = request.Nombre },
                    _ => throw new ArgumentException("Tipo de animal no valido")
                };

                return new
                {
                    Nombre = animal.Nombre,
                    Sonido = animal.HacerSonido()
                };
            }
            catch (ArgumentException error)
            {
                return BadRequest(new {Error = error.Message});
            }
        }
        #endregion

        #region 15. Encapsulacion: CuentaBancaria
        [HttpPost("depositar")]
        public ActionResult<object> Depositar(DepositoRequest request)
        {
            try
            {
                var cuenta = new CuentaBancaria("123456789");
                cuenta.Depositar(request.monto);

                return new
                {
                    Mensaje = "Deposito exitoso",
                    SaldoActual = cuenta.Saldo
                };
            }
            catch (ArgumentException error)
            {
                return BadRequest(new {Error = error.Message});
            }
        }
        #endregion

        #region 21. Validar Edad
        [HttpGet("validar-edad/{edad}")]
        public IActionResult ValidarEdad(int edad)
        {
            if (edad < 18)
            {
                return BadRequest(new
                {
                    Error = "Edad insuficiente",
                    Mensaje = "Debe ser mayor de 18"
                });
            }
            return Ok(new
            {
                Mensaje = "Edad valida",
                EsMayorDeEdad = true
            });
        }
        #endregion

        #region 22. Dividir con Try-Catch
        [HttpGet("dividir/{a}/{b}")]
        public IActionResult Dividir(double a, double b)
        {
            try
            {
                if (b == 0)
                    throw new DivideByZeroException("No se puede dividir por cero");

                var resultado = a / b;
                return Ok(new { Resultado = resultado });
            }
            catch (DivideByZeroException error)
            {
                return BadRequest(new
                {
                    Error = "Error de division",
                    Mensaje = error.Message
                });
            }
        }
        #endregion

        #region 23. Custom Exception
        [HttpGet("lanzar-error")]
        public IActionResult LanzarError()
        {
            try
            {
                throw new ExcepcionPersonalizada("Esta es una excepcion personalizada de prueba");
            }
            catch (ExcepcionPersonalizada error)
            {
                return StatusCode(500, new
                {
                    Error = "Excepcion personalizada",
                    Mensaje = error.Message,
                    Tipo = error.GetType().Name
                });
            }
        }
        #endregion

        #region 26. Filtrar por Precio
        [HttpGet("productos-caros")]
        public ActionResult<object> ObtenerProductosCaros()
        {
            var productos = new List<Producto>()
            {
                new Producto { Id = 1, Nombre = "Laptop", Precio = 1500.99m },
                new Producto { Id = 2, Nombre = "Mouse", Precio = 29.99m },
                new Producto { Id = 3, Nombre = "Monitor", Precio = 299.99m },
                new Producto { Id = 4, Nombre = "Teclado Mecanico", Precio = 89.99m },
                new Producto { Id = 5, Nombre = "Smartphone", Precio = 799.99m },
                new Producto { Id = 6, Nombre = "Auriculares", Precio = 15.99m },
                new Producto { Id = 7, Nombre = "Tablet", Precio = 450.00m }
            };

            var productosCaros = productos
                .Where(p => p.Precio > 100) 
                .ToList();  

            return new
            {
                TotalProductos = productos.Count,
                ProductosCaros = productosCaros.Count,
                Productos = productosCaros
            };
        }
        #endregion

        #region 27. Ordenar Usuarios por Edad
        [HttpGet("usuarios-ordenados")]
        public ActionResult<object> ObtenerUsuariosOrdenados(string orden = "asc")
        {
            var usuarios = new List<Usuario>()
            {
                new Usuario { Id = 1, Nombre = "Juan Perez", Edad = 30, Ciudad = "La Paz" },
                new Usuario { Id = 2, Nombre = "Maria Gonzalez", Edad = 25, Ciudad = "Cochabamba" },
                new Usuario { Id = 3, Nombre = "Carlos Lopez", Edad = 35, Ciudad = "Tarija" },
                new Usuario { Id = 4, Nombre = "Ana Martínez", Edad = 28, Ciudad = "Santa Cruz" },
                new Usuario { Id = 5, Nombre = "Pedro Rodriguez", Edad = 42, Ciudad = "La Paz" },
                new Usuario { Id = 6, Nombre = "Lucia Silva", Edad = 31, Ciudad = "Beni" },
                new Usuario { Id = 7, Nombre = "Diego Torres", Edad = 25, Ciudad = "Sucre" }
            };

            var usuariosOrdenados = orden.ToLower() switch
            {
                "desc" => usuarios
                    .OrderByDescending(u => u.Edad)
                    .ThenBy(u => u.Nombre)  
                    .ToList(),

                _ => usuarios
                    .OrderBy(u => u.Edad)
                    .ThenBy(u => u.Nombre)
                    .ToList()
            };

            return new
            {
                Orden = orden.ToLower(),
                TotalUsuarios = usuarios.Count,
                Usuarios = usuariosOrdenados
            };
        }
        #endregion

    }
}
