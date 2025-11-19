using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ocjenaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int zbroj = 0;
            int i = 1;

            while (i < 1000)
            {
                Console.Write("Unesite " + i + " ocjenu");
                int ocjena = Convert.ToInt32(Console.ReadLine());

                if (ocjena >= 1 && ocjena <= 5)
                {
                    zbroj = zbroj + ocjena;
                    i++;
                }
                else
                {
                    Console.WriteLine("Nepostojeca ocjena, ponovite unos");
                }
            }

            double prosjek = zbroj / 1000.0;
            Console.WriteLine("Prosjek ocjena je " + prosjek);
            Console.ReadKey();
        }
    }
}
