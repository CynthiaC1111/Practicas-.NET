using System;

class Arreglos
{
    static void Main()
    {
        //CREACION DEL ARREGLO CON 20 ESPACIOS
        int[] numeros = new int[20];

        //CONTADORES PARA REGISTRAR LOS MULTIPLOS DE 3 Y 5
        int contador3 = 0;
        int contador5 = 0;

        //INDICE GENERAL DEL ARRAY- CONMIENZA DESDE 0
        int indice = 0;

        //MENSAJES DE BIENVENIDA Y EXPLICACION DEL PROGRAMA
        Console.WriteLine("-------Bienvenido a nuestro contador de arreglos con 20 números :D -------");
        Console.WriteLine("Se muestran los múltiplos de 3 y de 5");


        //USO DE BUCLE PARA LLENAR LOS 20 ESPACIOS, CUANDO LLEGUE A 20 EL CICLO SE DETIENE
        while (indice < 20)
        {
            Console.Write("Introduce un número entero: ");
            string entrada = Console.ReadLine(); // Interpreta y lee lo que introduce el usuario

            //Validar que lo ingresado sea un número ES NUMERO = TRUE, DE LO CONTRARIO ESNUMERO=FALSE Y SE GUARDA EN NUMERO
            bool esNumero = int.TryParse(entrada, out int numero);

            if (!esNumero)
            {
                Console.WriteLine("Por favor, escribe un número válido, no se admiten letras ni simbolos especiales.\n");
                continue; // Manda de vuelta al inicio del ciclo 
            }

            //COMPROBACION DE MULTIPLOS YA SEAN 3 O 5 MEDIANTE RESIDUOS DE DIVISION
            bool esMultiplo3 = (numero % 3 == 0); //division entre 3 y no deja residuo
            bool esMultiplo5 = (numero % 5 == 0);

            if (esMultiplo3 && contador3 < 10) //Aqui el numero es multiplo de 3 y no se hayan ingresado los 10 numeros permitidos se ingresa al bloque
            {
                numeros[indice] = numero;
                contador3++;
                indice++;
                Console.WriteLine($"{numero} es un múltiplo de 3. (Se ha registrado {contador3}/10)");
            }
            else if (esMultiplo5 && contador5 < 10)
            {
                numeros[indice] = numero;
                contador5++;
                indice++;
                Console.WriteLine($" {numero} es un múltiplo de 5. (Llevas {contador5}/10)");
            }
            else if (esMultiplo3 && contador3 >= 10)
            {
                Console.WriteLine("Haz llegado al límite de 10 múltiplos de 3.");
            }
            else if (esMultiplo5 && contador5 >= 10)
            {
                Console.WriteLine("Haz alcanzado el límite de 10 múltiplos de 5.");
            }
            else
            {
                Console.WriteLine("El número que ingresaste no es múltiplo de 3 ni de 5.");
            }

            Console.WriteLine();
        }

        //MOSTRADOR DEL MARCADOR FINAL
        Console.WriteLine("\n=== TUS RESULTADOS SON ===");
        Console.WriteLine("Números almacenados:");
        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write(numeros[i] + " ");
        }

        Console.WriteLine($"\n\nEl Total de múltiplos de 3: {contador3}");
        Console.WriteLine($"El Total de múltiplos de 5: {contador5}");
    }
}
