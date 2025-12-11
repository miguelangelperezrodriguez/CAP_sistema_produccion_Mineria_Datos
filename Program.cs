using System.ComponentModel.Design;
using System.Drawing;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Towel;
using Towel.DataStructures;
using Towel.Mathematics;
using static Towel.Mathematics.Symbolics;



namespace CAPAnderson
{

    public struct informacion
    {
        // El primer valor de destinos es la CELDA de INICIO en todo el sistema.
        public  List<char> destinos { get; set; }
        // Valor  a superar nodos.
        public int valor { get; set; }
        public bool bvalorcentralsigue { get; set; }
    } 

    public struct estadoactual
    {
        public ushort nrocajon {get; set;}
        public char nroceldach {get; set;}
    }

    public class CAP
    {
        private

        const string FICHTEMPORAL = "salida.tmp";

        int[,] saltoentreCajones =
        {
                { 0, 0, 0 , 0, 1, 2 , 0, 4, 5 } ,   // cajero 1
                { 0, 0, 0 , 1, 2, 3 , 4, 5, 6 } ,   // cajero 2
                { 0, 0, 0 , 2, 3, 0 , 5, 6, 0 } ,   // cajero 3
                { 0, 1, 2 , 0, 4, 5 , 0, 7, 8 } ,   // cajero 4
                { 1, 2, 3 , 4, 5, 6 , 7, 8, 9 } ,   // cajero 5
                { 2, 3, 0 , 5, 6, 0 , 8, 9, 0 } ,   // cajero 6
                { 0, 4, 5 , 0, 7, 8 , 0, 0, 0 } ,   // cajero 7
                { 4, 5, 6 , 7, 8, 9 , 0, 0, 0 } ,   // cajero 8
                { 5, 6, 0 , 8, 9, 0 , 0, 0, 0 }     // cajero 9
        };

        // Informaciones que no funcionaron.
        Stack<char> stackinformaciones;
            // Sistema de produccion.
            // DEL 1 AL 9   TANTO CAJONES COMO CELDAS.

            // 1    2   3
            // 4    5   6
            // 7    8   9
            Array<IGraphWeighted<char, int>> sistemaproduccion;
            List<informacion> linstrucciones;      

            // Se establecen los nodos de A a I en todos los sistemas.
            void establecerNodosGrafos ()
            {
                for (int i = 0; i < sistemaproduccion.Length; i++)
                    for (char ch = 'A'; ch <= 'I'; ch++)
                        sistemaproduccion[i].Add(ch);
            }

            public 
                informacion informacionenentrada;
                estadoactual estadosistema;


        // EL FICHERO PRIMERO LEE EL SISTEMAM DE PRODUCCION DEL NRO. 5 QUE ES EL CENTRAL.
        // 
        // SU FORMATO ES :
        //
        //
        //<nro.sistema>
        //<coste>,<nodo>,<nodo>
        //<coste>,<nodo>,<nodo>...
        //<linea en blanco>
        //
        // ...

        public CAP()
        {
            List<IGraphWeighted<char, int>> sistemaproduccionaux = new List<IGraphWeighted<char, int>>();
            IGraphWeighted<char, int> sistemaproduccion1 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion2 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion3 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion4 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion5 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion6 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion7 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion8 = GraphWeightedMap.New<char, int>();
            IGraphWeighted<char, int> sistemaproduccion9 = GraphWeightedMap.New<char, int>();

            sistemaproduccionaux.Add(sistemaproduccion1);
            sistemaproduccionaux.Add(sistemaproduccion2);
            sistemaproduccionaux.Add(sistemaproduccion3);
            sistemaproduccionaux.Add(sistemaproduccion4);
            sistemaproduccionaux.Add(sistemaproduccion5);
            sistemaproduccionaux.Add(sistemaproduccion6);
            sistemaproduccionaux.Add(sistemaproduccion7);
            sistemaproduccionaux.Add(sistemaproduccion8);
            sistemaproduccionaux.Add(sistemaproduccion9);

            sistemaproduccion = sistemaproduccionaux.ToArray();

            // Borramos las listas.
            sistemaproduccionaux.Clear();

            establecerNodosGrafos ();

            // El cajon siempre es el central
            estadosistema.nrocajon = 5;
            // En principio por defecto es el superior izdo.
            estadosistema.nroceldach = 'A';

            stackinformaciones = new Stack<char>();


            // MENUS 
            Consola.iniciarConsola();

        }

        public CAP(string nombrefichero)
        {
            string rutaFichero = Directory.GetCurrentDirectory();
            rutaFichero += nombrefichero;

            string? linea;

            using (StreamReader sr = new StreamReader(rutaFichero))
            {
                // Lee la primera línea
                linea = sr.ReadLine();
                // Continúa leyendo hasta el final del archivo (cuando ReadLine() devuelve null)
                while (linea != null)
                {
                    // Leer rutas del sistema CENTRAL


                    
                    // Procesa la línea (por ejemplo, imprímela en la consola)
                    Console.WriteLine(linea);

                    // Lee la siguiente línea
                    linea = sr.ReadLine();
                }
            }
        }

        public uint cargarSistema (string nombrefichero)
        {
            string rutacompleta = Directory.GetCurrentDirectory();
            string ruta = Path.Combine(rutacompleta,nombrefichero);

            int nrocajon;
            char nodo_origen, nodo_destino;
            int valor;
            string linea1,linea2;

            // Limpiamos el sistema de producción.
            for (int i = 0; i <= 8; i++)
                sistemaproduccion[i].Clear();
            establecerNodosGrafos();

            try
            {
                // Crea un StreamReader para leer el archivo. Usa @ para la ruta o "" para la ruta relativa.
                using (StreamReader sr = new StreamReader(ruta))
                {

                    Console.ForegroundColor = ConsoleColor.White;

                    // Lee línea por línea hasta el final del archivo (cuando devuelve null)
                    for (int i=0;i<=8;i++)
                    {

                        // Leemos nro caja.
                        linea1 = sr.ReadLine();
                        if (linea1.Length == 0) continue;
                        if (!int.TryParse(linea1, out nrocajon))
                            return ctes.ERROR_CARGA_SISTEMA;
                        else
                            Console.WriteLine();
                            Console.WriteLine("CAJÓN NRO : " + nrocajon.ToString());

                            // Leemos las relaciones.
                            while ((linea2 = sr.ReadLine())!="")
                            {
                                if (linea2 == null) break;
                                if (linea1.Length == 0) break;
                                // Quitamos espacios de la lectura
                                string linea2sinesp = linea2.Replace(" ", "");

                                string[] parteslinea;
                                parteslinea = linea2sinesp.Split(','); 

                                // Leemos el nodo 1
                                if (!char.TryParse(parteslinea[0], out nodo_origen))
                                    return ctes.ERROR_CARGA_SISTEMA;
                                // Leemos el nodo 2
                                if (!char.TryParse(parteslinea[1], out nodo_destino))
                                    return ctes.ERROR_CARGA_SISTEMA;
                                if (!int.TryParse(parteslinea[2], out valor))
                                    return ctes.ERROR_CARGA_SISTEMA;

                                // Incluimos la realacion del grafo.
                                sistemaproduccion[nrocajon-1].Add(nodo_origen, nodo_destino, valor);

                                // Mostramos inclusión
                                Console.WriteLine(linea2sinesp);
                            }

                    }
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.WriteLine("<FIN_FICHERO>");
                    Console.BackgroundColor = ConsoleColor.Black;

                }
            }
            catch (Exception ex)
            {
                return ctes.ERROR_RUTA_FICHERO;
            }

            return ctes.SISTEMA_CARGADO;
        }

        // Carga instrucciones de un  ficheo de texto.
        public uint cargarInstrucciones (string nombrefichero)
        {
            string rutacompleta = Directory.GetCurrentDirectory();
            string ruta = Path.Combine(rutacompleta, nombrefichero);

            string linea;
            string[] lineaenpartes;   // Linea en partes
            char cnodo;     // Nodo leido en linea
            int valornodo;
            int valorcentrosigue;

            try
            {
                using (StreamReader sr = new StreamReader(ruta))
                {
                    Console.SetCursorPosition(0, 7);
                    Console.ForegroundColor = ConsoleColor.White;
                    linstrucciones = new List<informacion>();
                    informacion infoarellenar;
                    while ((linea = sr.ReadLine()) != null)
                    {

                        infoarellenar = new informacion();
                        infoarellenar.destinos = new List<char>();

                        lineaenpartes = linea.Split(',');

                        // Rellenamos los destinos
                        int idx = 0;
                        while (char.TryParse(lineaenpartes[idx], out cnodo))
                        {
                            infoarellenar.destinos.Add(cnodo);
                            idx++;
                        }

                        // Ponemos el valor.
                        if (!int.TryParse(lineaenpartes[idx], out valornodo))
                        {
                            return ctes.ERROR_CARGA_SISTEMA;
                        }
                        infoarellenar.valor = valornodo;
                        idx++;

                        // Si funciona el E o no.
                        // 1: continua
                        // 0 : termina.
                        if (!int.TryParse(lineaenpartes[idx], out valorcentrosigue))
                        {
                            return ctes.ERROR_CARGA_SISTEMA;
                        }
                        infoarellenar.bvalorcentralsigue = (valorcentrosigue == 1);

                        linstrucciones.Add(infoarellenar);

                        Console.WriteLine(linea);

                    }
                    
                    return ctes.SISTEMA_CARGADO;
                }
            }
            catch (Exception ex)
            {
                return ctes.ERROR_RUTA_FICHERO;
            }

            return ctes.SISTEMA_CARGADO;
        }

        public void guardarExcepciones(string nombreficherocarga)
        {
            if (nombreficherocarga.Length>0)
            { 
                string rutacompleta = Directory.GetCurrentDirectory();
                string ruta = Path.Combine(rutacompleta, nombreficherocarga);

                using (StreamWriter sw = new StreamWriter(ruta))
                {
                    // Convertir la pila a un array para poder iterar sobre ella
                    // y escribir los elementos en el orden en que están en la pila
                    // Se puede usar ToArray() o ToList()
                    char[] elements = stackinformaciones.ToArray();

                    // Escribir cada elemento en una nueva línea
                    foreach (char element in elements)
                    {
                        sw.WriteLine(element.ToString());
                    }
                }
            }
        }

        // Nro cajon de 1 a 9
        public void mostrarenConsolaDatosCajon(int nrocajon) {
            int coste;

            Console.ForegroundColor = ConsoleColor.White;

            // A-B
            var node = sistemaproduccion[nrocajon-1].DijkstraSearch('A', 'B', out coste);
            if ((coste>0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 7);
                Console.Write(coste.ToString());
            }
            // B-A
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('B', 'A', out coste);
            if ((coste>0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 7);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(3, 7);
                Console.Write("<-");
                Console.SetCursorPosition(8, 7);
                Console.Write("--");
            }

            // B-C
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('B', 'C', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 7);
                Console.Write(coste.ToString());
            }
            // C-B
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('C', 'B', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 7);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(13, 7);
                Console.Write("<-");
                Console.SetCursorPosition(18, 7);
                Console.Write("--");
            }

            // D-E
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('D', 'E', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 12);
                Console.Write(coste.ToString());
            }
            // E-D
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('E', 'D', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 12);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(3, 12);
                Console.Write("<-");
                Console.SetCursorPosition(8, 12);
                Console.Write("--");
            }


            // E-F    
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('E', 'F', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 12);
                Console.Write(coste.ToString());
            }
            // F-E
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('F', 'E', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 12);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(13, 12);
                Console.Write("<-");
                Console.SetCursorPosition(18, 12);
                Console.Write("--");
            }

            // G-H
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('G', 'H', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 17);
                Console.Write(coste.ToString());
            }
            // H-G
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('H', 'G', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(5, 17);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(3, 17);
                Console.Write("<-");
                Console.SetCursorPosition(8, 17);
                Console.Write("--");
            }

            // H-I
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('H', 'I', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 17);
                Console.Write(coste.ToString());
            }
            // I-H
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('I','H', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(15, 17);
                Console.Write(coste.ToString());
                // Modificamos las flechas.
                Console.SetCursorPosition(13, 17);
                Console.Write("<-");
                Console.SetCursorPosition(18, 17);
                Console.Write("--");
            }


            // A-D
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('A', 'D', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(0, 9);
                Console.Write(coste.ToString());
            }
            // D-A
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('D', 'A', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(0, 9);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(1, 8);
                Console.Write('^');
                Console.SetCursorPosition(1, 11);
                Console.Write("|");
            }

            // D-G
            node =sistemaproduccion[nrocajon - 1].DijkstraSearch('D', 'G', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(0, 14);
                Console.Write(coste.ToString());
            }
            // G-D
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('G', 'D', out coste);
            if ((coste > 0) && (node.Count()==2))
            {
                Console.SetCursorPosition(0, 14);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(1, 13);
                Console.Write('^');
                Console.SetCursorPosition(1, 16);
                Console.Write("|");
            }

            // B-E
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('B', 'E', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(10, 9);
                Console.Write(coste.ToString());
            }
            // E-B
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('E', 'B', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(10, 9);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(11, 8);
                Console.Write('^');
                Console.SetCursorPosition(11, 11);
                Console.Write("|");
            }

            // E-H
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('E', 'H', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(10, 14);
                Console.Write(coste.ToString());
            }
            // H-E
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('H', 'E', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(10, 14);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(11, 13);
                Console.Write('^');
                Console.SetCursorPosition(11, 16);
                Console.Write("|");
            }

            // C-F
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('C', 'F', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(20, 9);
                Console.Write(coste.ToString());
            }
            // F-C
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('F', 'C', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(20, 9);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(21, 8);
                Console.Write('^');
                Console.SetCursorPosition(21, 11);
                Console.Write("|");
            }

            // F-I
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('F', 'I', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(20, 14);
                Console.Write(coste.ToString());
            }
            // I-F
            node = sistemaproduccion[nrocajon - 1].DijkstraSearch('I', 'F', out coste);
            if ((coste > 0) && (node.Count() == 2))
            {
                Console.SetCursorPosition(20, 14);
                Console.Write(coste.ToString());
                Console.SetCursorPosition(21, 13);
                Console.Write('^');
                Console.SetCursorPosition(21, 16);
                Console.Write("|");
            }

        }

        // Devuelve bool si el valor es suficiente.
        /*
        public bool validarinformacion(informacion info)
        {
            /*
            int coste = 0;
            sistemaproduccion.DijkstraSearch(info.origen, info.destino, out coste);
            return (coste <= info.valor);
            */
        //}
        /*
        // E ste no guarda la informacion en pila si se hizo la accion.
        public void introducirinformacion (informacion info,List<char> camino,out int costetotal,
            out bool bllega,out bool bsuficvalor)
        {
            int totalcost;
            /*
            foreach (var node in sistemaproduccion.DijkstraSearch(info.origen, info.destino, out totalcost))
            {
                camino.Add(node);
            }
            costetotal = totalcost;
            if (costetotal == 0)
            {
                bllega = false;
                bsuficvalor = false;
            }
            else if ((!(info.valor >= costetotal)) && (costetotal > 0))
            {
                stackinformaciones.Push(info);
                bllega = true;
                bsuficvalor = false;
            }
            else
            {
                bllega = true;
                bsuficvalor = true;
            }
        } */

        public static void mostrarcamino (List<char> camino)
        {
            foreach (var a in camino)
                Console.Write($"{a} ");
            Console.WriteLine();
        }

        private static uint TransformarLetraANro(char nodo)
        {
            switch (nodo) {
                case 'A': return 0;
                case 'B': return 1;
                case 'C': return 2;
                case 'D': return 3;
                case 'E': return 4;
                case 'F': return 5;
                case 'G': return 6;
                case 'H': return 7;
                case 'I': return 8;
                default: return 1000;
            }
        }

        private void EscribirCamino(List<string> camino)
        {
            foreach (string nodo in camino)
                Console.Write($"{nodo} ");
            Console.WriteLine();
        }

        // Algoritmo para recorrer sistema
        public void simularSistema()
        {

            stackinformaciones.Clear();

            Console.WriteLine();
            Console.WriteLine("Ejecución de instrucciones");
            Console.WriteLine("==========================");
            Console.WriteLine();

            string rutacompletatemporal = Path.Combine(Directory.GetCurrentDirectory(),
                FICHTEMPORAL);
            StringBuilder sbsalida = new StringBuilder();


            foreach (informacion inform in linstrucciones)
            {
                int cajoninicial = 5;
                char celdainicio = 'A';
                bool bcentrosigue = inform.bvalorcentralsigue;

                int costeinicial = inform.valor;
                int costeparapagar = inform.valor;
                int totalcoste = 0;

                List<string> camino = new List<string>();

                int cajon = cajoninicial;
                bool bsupero = false;
                string ultimocamino = "";

                foreach (char signodo in inform.destinos)
                {

                    int costecamino;
                    sistemaproduccion[cajon - 1].DijkstraSearch('A', signodo, out costecamino);
                    if ((costecamino <= costeparapagar) && (!bsupero))
                    {
                        costeparapagar -= costecamino;
                        totalcoste += costecamino;
                        camino.Add(cajon.ToString() + signodo);

                        // Guardamos el camino final para guardarlo.
                        ultimocamino = ultimocamino + cajon.ToString() + signodo + ",";

                        // Mostramos camino actual
                        EscribirCamino(camino);
                        // Verificamos si es E (central) y ahi para.
                        if ((signodo == 'E') && (!bcentrosigue))
                            break;
                        // Vemos siguiente cajon y nodo (signodo)
                        // Trasladamos LETRA NODO a nro.
                        uint nronodo = TransformarLetraANro(signodo);
                        cajon = saltoentreCajones[cajon - 1, nronodo];

                        // Es esquina. Terminar.
                        if (cajon == 0)
                            break;
                    }
                    // Guardamos el nodo en no recorridos
                    else
                    {
                        bsupero = true;
                    }
                    
                    if (bsupero)
                        stackinformaciones.Push(signodo);

                }

                // Guardar camino en fichero
                ultimocamino += costeinicial.ToString() + "-" + totalcoste.ToString() + "=";
                ultimocamino += costeparapagar.ToString();
                sbsalida.AppendLine(ultimocamino);

                Console.WriteLine();

            }

            File.WriteAllText(rutacompletatemporal, sbsalida.ToString(),
                Encoding.UTF8);

        }

        public void copiarFicheroASalida(string nombreficherocarga)
        {
            string rutacompleta = Directory.GetCurrentDirectory();
            string rutadestino = Path.Combine(rutacompleta, nombreficherocarga);
            string rutaorigen = Path.Combine(rutacompleta, FICHTEMPORAL);

            try
            {
                File.Copy(rutaorigen, rutadestino);
                Consola.mostrarMensajeCopia();

            }
            catch 
            { Consola.mostrarErrordeRutaFichero(); }

        }

    }

    internal class Program
    {

        private static  CAP sistemaCAP = new CAP();
        private static bool bsistemacargado = false;

        static void Main(string[] args)
        {
            /*
            Console.WriteLine("  Weighted Graph Example-------------------");
            Console.WriteLine();
            Console.WriteLine("    Graph:");
            Console.WriteLine();
            Console.WriteLine("      [A]--10->[B]--15->[C]   ");
            Console.WriteLine("       |        |        |    ");
            Console.WriteLine("       5        20       2    ");
            Console.WriteLine("       |        |        |    ");
            Console.WriteLine("       V        V        V    ");
            Console.WriteLine("      [D]--35->[E]--10->[F]   ");
            Console.WriteLine("       |        |        |    ");
            Console.WriteLine("       55       30       65   ");
            Console.WriteLine("       |        |        |    ");
            Console.WriteLine("       V        V        V    ");
            Console.WriteLine("      [G]--40->[H]--40->[I]   ");
            Console.WriteLine();*/

            sistemaCAP = new CAP();

            var opcion1 = '0';
            string nombreficherocarga = "";
            string nombreficheroinstrucciones = "";
            uint ires;
            int cajon;

            do
            {
                opcion1=Consola.mostrarMenu(bsistemacargado);
                switch (opcion1)
                {
                    case ctes.N1_OPCION_SALIR: 
                        return;
                        break;
                    case ctes.N1_OPCION_CARGAR_SISTEMA:
                        if (!bsistemacargado)
                        {
                            nombreficherocarga = Consola.pedirFichero();
                            ires = sistemaCAP.cargarSistema(nombreficherocarga);
                            if (ires == 1)
                                Consola.mostrarErrordeRutaFichero();
                            else if (ires == 2)
                                Consola.mostrarErrordeCargaSistema();
                            else if (ires == 0)
                            {
                                Consola.mostrarOKdeFichero();
                                bsistemacargado = true;
                            }
                        }
                        else
                        {
                            nombreficheroinstrucciones = Consola.pedirFichero();
                            ires = sistemaCAP.cargarInstrucciones(nombreficheroinstrucciones);
                            if (ires == ctes.SISTEMA_CARGADO)
                                sistemaCAP.simularSistema();

                            Consola.esperarPulsacion();
                            // Pedimos si queremos salida
                            Consola.limpiarPantalla();
                            nombreficherocarga= Consola.pedirFicheroSalida();
                            sistemaCAP.copiarFicheroASalida(nombreficherocarga);
                            Console.ReadKey();
                            nombreficherocarga = Consola.pedirFicheroSalidaExcepciones();
                            sistemaCAP.guardarExcepciones(nombreficherocarga);
                        }
                        // Pedir si hay ficheros de graficos.
                        break;
                    case ctes.N1_OPCION_MOSTRAR_SISTEMA:
                        cajon = Consola.pedirCajon();
                        Consola.mostrarCajonsindatos();
                        sistemaCAP.mostrarenConsolaDatosCajon(cajon);
                        Console.ReadKey();
                        break;

                }
            } while (true);
        }
    }
    
}
