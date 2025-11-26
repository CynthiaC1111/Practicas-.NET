// See https://aka.ms/new-console-template for more information

using System;

class NUMEROS
{
    static void Main()
    {
        while (true)
        {
//MUESTRA MENSAJE DE BIENVENIDA
            Console.WriteLine("Bienvenido a la Calculadora de números pares e impares");

//INPUT PARA INGRESAR EL NUMERO
            Console.Write("Por favor, ingresa un número: ");
            string input = Console.ReadLine()!;
            int numero;

//CONDICIONALES PARA MOSTRAR SI ES NUMERO PAR O IMPAR, O CERO
            if (int.TryParse(input, out numero))
            {
                if (numero == 0)
                    Console.WriteLine("El número que ingresaste es cero");
                else if (numero % 2 == 0)
                    Console.WriteLine("El número que ingresaste es par");
                else
                    Console.WriteLine("El número que ingresaste es impar");
            }
            else
            {
                Console.WriteLine("Por favor, ingresa un número válido.");
            }
//REPERTIR CICLO
            Console.Write("Deseas continuar? (si/no): ");
            string respuesta = Console.ReadLine()!.ToLower();
            if (respuesta != "si") break;
        }
    }
}
