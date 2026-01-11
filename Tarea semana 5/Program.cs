
using System;

namespace ListasTuplas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 1");
            new Asignaturas().Mostrar();

            Console.WriteLine("\nEJERCICIO 2");
            new Estudiante().MostrarEstudios();

            Console.WriteLine("\nEJERCICIO 3");
            var notas = new NotasCurso();
            notas.CargarNotasDemo();
            notas.MostrarResultados();

            Console.WriteLine("\nEJERCICIO 4");
            new NumerosInvertidos().MostrarInvertido();

            Console.WriteLine("\nEJERCICIO 5");
            new Precios().MostrarExtremos();
        }
    }
}
