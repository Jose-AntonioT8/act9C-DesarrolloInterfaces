using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 12, 30, 4, 5 };
            int numMen = numbers[0];
            int posicionNumMen = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < numMen)
                {
                    numMen = numbers[i];
                    posicionNumMen = i;
                }
            }
            Console.WriteLine("El numero menor es: " + numMen + " y su posicion es: " + posicionNumMen);
        }
    }
}
