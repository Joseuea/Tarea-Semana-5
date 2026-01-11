
using System;
using System.Collections.Generic;

namespace ListasTuplas
{
    class NotasCurso
    {
        List<string> Materias = new List<string>
        { "Matemáticas", "Física", "Química", "Historia", "Lengua" };
        List<double> Notas = new List<double>();

        public void CargarNotasDemo()
        {
            Notas.AddRange(new double[]{8.5, 9, 7.8, 8, 9.2});
        }

        public void MostrarResultados()
        {
            for (int i = 0; i < Materias.Count; i++)
                Console.WriteLine($"{Materias[i]}: {Notas[i]}");
        }
    }
}
