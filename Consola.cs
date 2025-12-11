

using System.Net.Http.Headers;

namespace CAPAnderson
{
    public class Consola
    {
        public static void iniciarConsola()
        {
            Console.SetWindowSize(100, 30);
            Console.SetBufferSize(100, 30);
        }

        public static char mostrarMenu(bool bsistemacargado)
        {
            var tecla = '0';
            int ymenu = 0;
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("MENÚ DEL CAP");
            Console.WriteLine("============");
            Console.ReadKey();
            Console.SetCursorPosition(0, 2);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            if (bsistemacargado)
                Console.WriteLine("1.Cargar instrucciones");
            else
                Console.WriteLine("1.Cargar sistema de producción.");
            Console.WriteLine("2.Mostrar celda tipo Patrón.");
            Console.WriteLine("0.Salir");
            do
            {
                tecla = Console.ReadKey().KeyChar;
            } while ((tecla != '0') && (tecla != '1') && (tecla != '2'));
            return tecla;
        }

        public static string pedirFichero()
        {
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.Write("Nombre del fichero :");
            Console.ForegroundColor = ConsoleColor.White;
            return Console.ReadLine();
        }

        public static string pedirFicheroSalida()
        {
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nombre del fichero de salida :");
            Console.ForegroundColor = ConsoleColor.White;
            return Console.ReadLine();
        }

        public static string pedirFicheroSalidaExcepciones()
        {
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nombre del fichero de salida de excepciones:");
            Console.ForegroundColor = ConsoleColor.White;
            return Console.ReadLine();
        }

        public static int pedirCajon()
        {
            char cajonleido;

            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nro. del cajón [1-9] :");
            Console.ForegroundColor = ConsoleColor.White;
            
            cajonleido = Console.ReadKey().KeyChar;

            if ((cajonleido < '1') || (cajonleido > '9'))
                return -1;
            else return (cajonleido - '0');
        }

        public static void mostrarCajonsindatos()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(0, 7);

            Console.WriteLine("[A]--   ->[B]--   ->[C]");               // LINEA 7
            Console.WriteLine(" |         |         |");                // LINEA 8
            Console.WriteLine("                       ");               // LINEA 9
            Console.WriteLine(" |         |         | ");               // LINEA 10
            Console.WriteLine(" V         v         v ");               // LINEA 11
            Console.WriteLine("[D]--   ->[E]--   ->[F]");               // LINEA 12
            Console.WriteLine(" |         |         |");                // LINEA 13
            Console.WriteLine("                       ");               // LINEA 14
            Console.WriteLine(" |         |         | ");               // LINEA 15
            Console.WriteLine(" V         v         v ");               // LINEA 16
            Console.WriteLine("[G]--   ->[H]--   ->[I]");               // LINEA 17
        }

        public static void mostrarErrordeRutaFichero()
        {
            Console.SetCursorPosition(0,5);
            Console.WriteLine(new string(' ', 100));
            Console.SetCursorPosition(0,5);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Fichero no encontrado.");
            Console.ReadKey();
        }

        public static void mostrarErrordeCargaSistema()
        {
            Console.SetCursorPosition(0, 5);
            Console.WriteLine(new string(' ', 100));
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Error al cargar el sistema.");
            Console.ReadKey();
        }


        public static void mostrarOKdeFichero()
        {
            Console.SetCursorPosition(0, 5);
            Console.WriteLine(new string(' ', 100));
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("SISTEMA CARGADO."); 
            Console.ReadKey();
        }
        public static void mostrarMensajeCopia()
        {
            Console.SetCursorPosition(0, 5);
            Console.WriteLine(new string(' ', 100));
            Console.SetCursorPosition(0, 5);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("SALIDA TRANSFERIDA.");
            Console.ReadKey();
        }

        public static void limpiarPantalla()
        {
            Console.Clear();
        }

        public static void esperarPulsacion()
        {
            Console.WriteLine();
            Console.WriteLine("Pulse una tecla para continuar.");
            Console.ReadKey();
            Console.WriteLine();
        }

    }
}
