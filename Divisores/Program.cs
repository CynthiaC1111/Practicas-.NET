using System;

class DIVISORES
{
    static void Main()
    {
        // Creamos un arreglo para guardar los 5 números del usuario
        int[] listaNumeros = new int[5];

        Console.WriteLine("Bienvenido al Programa de Divisores :D");
        Console.WriteLine("Este programa te mostrará los divisores de cada número que ingreses");

        // Se piden al usuario los 5 numeros
        //Usamos for que se repite 5 veces
        //El contador inicia desde 0, no desde 1
        //El ciclo se ejecuta si i es < que listaNumeros.Length
        for (int i = 0; i < listaNumeros.Length; i++)
        {
            Console.Write($"*Por favor, ingresa el número {i + 1}: ");
            listaNumeros[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Los divisores obtenidos para cada número que ingresaste son:");

        // Se recorre cada espacio del array y calcula los divisores de cada numero
        foreach (int numero in listaNumeros)
        {
            Console.Write($"**Del {numero} = (");




            // Realiza la busqueda de los divisores
            //Comienza desde 1 porque todos los numeros son divisibles entre 1
            //i<= porque todos los numeros son divisibles entre ellos mismos
            for (int i = 1; i <= numero; i++)
            {
                //Calculo mediante residuos, si es 0 es divisor
                if (numero % i == 0)
                {
                    // Si es divisor I, se muestra
                    Console.Write(i);

                    // En caso que no sea el ultimo divisor se pone,
                    if (i != numero)
                        Console.Write(", ");
                }
            }
            Console.WriteLine(")");
        }
    }
    
    
}
