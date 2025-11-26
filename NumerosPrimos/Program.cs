using System;

class CalculadoraNumerosPrimos
{
    static void Main()
    {
        //SALUDO AL USUARIO
        Console.WriteLine("Hola, Bienvenido a la Calculadora de Numeros Primos :D");

        //SOLICITAR AL USUARIO EL PRIMER NUMERO
        Console.Write("Por favor, ingresa el primer número: ");
        //Conversión del String a INT
        int num1 = int.Parse(Console.ReadLine()!);


        //SOLICITAR AL USUARIO EL SEGUNDO NUMERO
        Console.Write("Por favor, ingresa el segundo número: ");
        //Conversión del String a INT
        int num2 = int.Parse(Console.ReadLine()!);

        // SUMA DE NUMERO UNO MÁS NUMERO DOS
        int suma = num1 + num2;

        Console.WriteLine($"Los numeros que ingresaste son {num1} + {num2} y dan como resultado = {suma}");

        // VERIFICAR SI LA SUMA ES NUMERO PRIMO O NO
        //TRUE ES PRIMO, FALSE NO ES PRIMO
        if (EsPrimo(suma))
        {
            Console.WriteLine($"El resultado obtenido {suma} es un número primo.");
        }
        else
        {
            Console.WriteLine($"El resultado obtenido {suma} no es un número primo.");
        }
    }
    
    //Método que sirve para determinar si es primo mediante true o no mediante false
    //Un numero primo solo se puede dividir entre 1 y el mismo sin dejar residuos
    static bool EsPrimo(int numero)
    {
        if (numero <= 1) return false; // En caso que de 0 y 1 no son primos y termina método


        for (int i = 2; i < numero; i++)
        {
            if (numero % i == 0)
                return false; // Encontramos un divisor, no es primo
        }

        return true; // En caso que no se encuentre ningun divisor, es primo
    }
}
