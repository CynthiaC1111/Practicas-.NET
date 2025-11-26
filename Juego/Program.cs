using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "Adivina el Número Mágico";
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;

        ParticulasDecorativas();
        MostrarTitulo();
        PantallaCarga();
        MostrarMenu();
        Jugar();
    }

    // ANIMACIONES
    static void ParticulasDecorativas()
    {
        string[] simbolos = { "✦", "★", "❖", "✧", "✩" };
        Random rnd = new Random();

        for (int i = 0; i < 30; i++)
        {
            Console.ForegroundColor = (ConsoleColor)rnd.Next(1, 16);
            Console.Write(simbolos[rnd.Next(simbolos.Length)]);
            Thread.Sleep(40);
        }
        Console.ResetColor();
        Console.WriteLine("\n");
    }

    // TÍTULO ASCII  /////////
    static void MostrarTitulo()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(@"
 █████╗ ██████╗ ██╗██╗   ██╗██╗███╗   ██╗ █████╗ 
██╔══██╗██╔══██╗██║██║   ██║██║████╗  ██║██╔══██╗
███████║██.    .██║ ██  █║██║██╔██╗   ██║███████║
██╔══██║██╔══██╗██║╚██╗ ██╔╝██║██║╚██╗██║██╔══██║
██║  ██║██║███║ ██║ ╚████╔╝ ██║██║ ╚████║██║  ██║
╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═══╝  ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝
        ");
        Console.ResetColor();
        Console.WriteLine();
    }

    // PANTALLA DE CARGA //////////
    static void PantallaCarga()
    {
        Console.Write("Cargando");
        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(300);
            Console.Write(".");
        }
        Console.Clear();
    }

    //  MENÚ CON DECORACIONES///////////
    static void MostrarMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("══════════════════════════════════════════════");
        Console.WriteLine(" Hola, Eres bienvenido al Juego del Número Mágico :DDD");
        Console.WriteLine("══════════════════════════════════════════════");
        Console.ResetColor();

        Console.WriteLine(" A CONTINUACIÓN LAS REGLAS DEL JUEGO SON TUMMMM TUM TUMMMMM:");
        Console.WriteLine("1. Yo elegiré un número del 1 al 50.");
        Console.WriteLine("2️. Tú tratarás de adivinarlo.");
        Console.WriteLine("3️.Te daré pistas de mayor/menor.");
        Console.WriteLine("4️Hay un Cronómetro activo por lo cual puedes romper el tiempo anterior");
        Console.WriteLine("5️5. Contiene Decoraciones mágicas ");

        Console.WriteLine("\n Da clic a ENTER para comenzar...");
        Console.ReadLine();
        Console.Clear();
    }

    // LÓGICA DEL JUEGO ////////
    static void Jugar()
    {
        Random random = new Random();
        int numeroSecreto = random.Next(1, 51);
        int intento = 0;
        int numeroUsuario = 0;

        Stopwatch cronometro = new Stopwatch();
        cronometro.Start();

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(" He pensado un número entre 1 y 50... ¿cuál crees que es?");
        Console.WriteLine();
        Console.ResetColor();

        while (numeroUsuario != numeroSecreto)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Ingresa tu número: ");
            string? entrada = Console.ReadLine();   // <-- Lectura segura

            if (entrada == null || !int.TryParse(entrada, out numeroUsuario))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" ¡¡¡¡¡¡ Solo números válidos, por favor. !!!!!!!");
                Console.ResetColor();
                continue;
            }

            intento++;

            if (numeroUsuario < numeroSecreto)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(" XXXX El número mágico es más grande ");
            }
            else if (numeroUsuario > numeroSecreto)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("XXXX El número mágico es más pequeño ");
            }

            ParticulasDecorativas();
        }

        cronometro.Stop();

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("\n ¡FELICIDADES! ");
        Console.WriteLine("Haz adivinado el número mágico :DDDDDD");
        Console.ResetColor();

        Console.WriteLine($"✔️ Número correcto: {numeroSecreto}");
        Console.WriteLine($"✔️ Intentos: {intento}");
        Console.WriteLine($"✔️ Tiempo: {cronometro.Elapsed.TotalSeconds:F2} segundos ⏱");

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\nGracias por jugar :DDDD");
        Console.ResetColor();
    }
}
