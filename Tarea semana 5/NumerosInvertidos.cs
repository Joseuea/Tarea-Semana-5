
using System;
using System.Collections.Generic;

namespace ListasTuplas
{
    class NumerosInvertidos
    {
        public void MostrarInvertido()
        {
            List<int> nums = new List<int>();
            for (int i = 1; i <= 10; i++) nums.Add(i);
            nums.Reverse();
            Console.WriteLine(string.Join(", ", nums));
        }
    }
}
