using System;
class CalculadoraDosNumeros
{
    static void Main(string[] args)
    {
        //MUESTRA MENSAJE DE BIENVENIDA A LA CALCULADORA DE DOS NUMEROS
        Console.WriteLine("Bienvenido a la Calculadora :D");

        //SE PIDE AL USUARIO QUE INGRESE EL 1ER NUMERO
        Console.WriteLine("Por favor, escribe el primer número que venga a tu mente:");
        //SE USA DOUBLE PARA ADMITIR DECIMALES Y QUE NO SALGA ERROR
        double num1 = Convert.ToDouble(Console.ReadLine());
        //SE INGRESA EL 2DO NUMERO
        Console.WriteLine("Ahora, escribe el segundo número, por favor:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        //SE LISTA LA CONVERSION DE OPERACIONES BASICAS
        double suma = num1 + num2;
        double resta = num1 - num2;
        double multiplicacion = num1 * num2;
        //Lanza error en caso que el denominador sea 0,no es posible realizar esa operacion
        double division = num1 != 0 ? num1 / num2 : double.NaN; 
        double potencia = Math.Pow(num1, num2);

        //MOSTRAR RESULTADOS DE CADA OPERACION 
       Console.WriteLine("\nLos resultados de cada operación son:");
        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Resta: " + resta);
        Console.WriteLine("Multiplicación: " + multiplicacion);
//Si el usuario ingresa un 0 en el segundo numero, no se hace la división porque no se puede dividir entre 0.
    if (num2 != 0)
    {
    Console.WriteLine("División: " + division);
    }
    else
    {
    Console.WriteLine("División: no se permite dividir entre 0");
    }

        Console.WriteLine("Potencia: " + potencia);
    }

}

