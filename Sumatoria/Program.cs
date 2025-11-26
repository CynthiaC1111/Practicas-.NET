using System;

class Sumatoria
{
    static void Main()
    {

        Console.WriteLine("Bienvenido, esta calculadora sirve para sumar números pares y muestra el producto de números impares");
        Console.WriteLine("---si pones 0 termina el proceso---");

        // Variable donde se guardarán los números
        int numero;
        // Variable donde se sumarán los números pares . El 0 se usa para sumar
        int pares = 0;    
        // Variable donde se multiplicaran los impares. El 1 se usa para multiplicar
        int productoImpar = 1; 


    //Inicio del bucle 
        while (true)
        {
            Console.Write("Por favor ingresa los números :D ");
            numero = Convert.ToInt32(Console.ReadLine()); 

            if (numero == 0)
            {
            //Aqui termina el ciclo en caso que el usuario ingrese 0
                break;
            }

    //Se determina si el numero es par o impar mediante division
    //En caso que de residuo 0 es par 
            if (numero % 2 == 0)
            {
                //suma de numeros pares
                pares += numero; 
            }
            else
            {
                //En caso que no de residuo 0, es impar y se multiplica
                productoImpar *= numero; 
            }
        }

        // Mostrar resultados finales
        Console.WriteLine("\n La suma total de tus números pares es: " + pares);
        Console.WriteLine(" El producto de los números impares que ingresaste es: " + productoImpar);
    }
}
