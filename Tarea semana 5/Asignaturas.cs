
using System;
using System.Collections.Generic;

namespace ListasTuplas
{
    class Asignaturas
    {
        public List<string> Materias = new List<string>
        { "Matemáticas", "Física", "Química", "Historia", "Lengua" };

        public void Mostrar()
        {
            foreach (var m in Materias)
                Console.WriteLine(m);
        }
    }
}
