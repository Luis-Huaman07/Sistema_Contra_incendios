using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Media;

namespace ClassLibrary1
{
    public class Class1
    {
        public void temperatura()
        {
        
            Random Random = new Random();
            while (true)
            {


                float t = Random.Next(0, 101);
                Console.WriteLine("LA TEMPERATURA ES DE:" + t);


                if (t > 57)
                {
                    Console.WriteLine("TEMPERATURA ANORMAL");
                }
                else
                {
                    Console.WriteLine("TEMPERATURA NORLMAL");
                }
                Thread.Sleep(1500);




                if (t > 57)
                {
                    Console.WriteLine("SE ESTA DETECTANDO UNA TEMPERATURA ANORMAL");

                    sonido();
                    Console.WriteLine("ALERTA EN EL PRIMER PISO:");
                    pisos();
                    Thread.Sleep(3000);

                    Console.Clear();
                    texto();
                    Console.Clear();
                    alerta();
                    Console.Clear();
                    activacion();

                }
            }
        }
        public void texto()
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("ALERTA DE INCENDIO");
            Console.WriteLine("EL PROTOCOLO SE ACTIVARA EN: ");
            Thread.Sleep(1500);
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" 5 ");
            Console.Beep(700, 600);
            Thread.Sleep(100);
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" 4 ");
            Console.Beep(700, 600);
            Thread.Sleep(100);
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" 3 ");
            Console.Beep(700, 600);
            Thread.Sleep(100);
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" 2 ");
            Console.Beep(700, 600);
            Thread.Sleep(100);
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(" 1 ");
            
            Console.Beep(1500, 800);
            Console.BackgroundColor = ConsoleColor.Black;
            Thread.Sleep(100);
           
            Console.Clear();
        }
        public void pisos()
        {
            Random rnd = new Random();
            int Piso_Minio = 1;
            int Piso_Maxio = 4;
            int p = rnd.Next(Piso_Minio, Piso_Maxio + 1);
            Console.WriteLine("Se esta incendiando el piso: " + p);
        }
        public void alerta()
        {
            string[] letraA = {
            "   *   ",
            "  * *  ",
            " ***** ",
            " *   * ",
            " *   * "
        };

            string[] letraL = {
            " *     ",
            " *     ",
            " *     ",
            " *     ",
            " ***** "
        };

            string[] letraE = {
            " ***** ",
            " *     ",
            " ***** ",
            " *     ",
            " ***** "
        };

            string[] letraR = {
            " ****  ",
            " *   * ",
            " ****  ",
            " *  *  ",
            " *   * "
        };

            string[] letraT = {
            " ***** ",
            "   *   ",
            "   *   ",
            "   *   ",
            "   *   "
        };

            // Crear el mensaje ALERTA
            for (int i = 0; i < letraA.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(letraA[i] + "  " + letraL[i] + "  " + letraE[i] + "  " + letraR[i] + "  " + letraT[i] + "  " + letraA[i]);
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Por favor, evacuen el edificio inmediatamente!!!");
            Console.WriteLine("Diríjanse a la salida de emergencia más cercana!!!");
            Console.WriteLine("No utilizar el acensor!!!");
            Console.WriteLine("Utilizar las escaleras de emergencia!!!");
            Thread.Sleep(3000); 
            Console.Clear();
        }
        public void sonido()
        {
            SoundPlayer sonido = new SoundPlayer("alarm-26718.wav");
            sonido.Play();
        }
       
        public void activacion()
        {
            SoundPlayer sonido = new SoundPlayer("A.wav");
            sonido.Play();
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║ Activando protocolo contra incendios sector N°1 ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Aspersor N°1-ACTIVADO");                        
            Console.WriteLine(" Luces estroboscopicas-ACTIVADO");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║ Activando protocolo contra incendios sector N°2 ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Aspersor N°2-ACTIVADO");
            Console.WriteLine(" Luces estroboscopicas-ACTIVADO");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║ Activando protocolo contra incendios sector N°3 ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Aspersor N°3-ACTIVADO");
            Console.WriteLine(" Luces estroboscopicas-ACTIVADO");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║ Activando protocolo contra incendios sector N°4 ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Aspersor N°4-ACTIVADO");
            Console.WriteLine(" Luces estroboscopicas-ACTIVADO");
            
            
            Console.ReadKey();
        }
    }
    
}
