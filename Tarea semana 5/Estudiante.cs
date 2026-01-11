
using System;
using System.Collections.Generic;

namespace ListasTuplas
{
    class Estudiante
    {
        public List<string> Materias = new List<string>
        { "Matemáticas", "Física", "Química", "Historia", "Lengua" };

        public void MostrarEstudios()
        {
            foreach (var m in Materias)
                Console.WriteLine($"Yo estudio {m}");
        }
    }
}
