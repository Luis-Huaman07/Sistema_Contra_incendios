using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;
using System.Media;

namespace SistemaContraIncendios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine("║ SISTEMA CONTRA INCENDIOS ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
            Class1 te = new Class1();
            te.temperatura();
            Console.ReadKey();
            
            
        }
    }
}
