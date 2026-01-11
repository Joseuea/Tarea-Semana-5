
using System;
using System.Collections.Generic;
using System.Linq;

namespace ListasTuplas
{
    class Precios
    {
        public void MostrarExtremos()
        {
            List<int> precios = new List<int>{50,75,46,22,80,65,8};
            Console.WriteLine("Min: " + precios.Min());
            Console.WriteLine("Max: " + precios.Max());
        }
    }
}
