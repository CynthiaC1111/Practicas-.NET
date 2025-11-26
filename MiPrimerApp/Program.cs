using System;
//Sirve para leer y escribir en pantalla


class PrimerPrograma
{
//Se organizan por clases    
    static void Main(string[] args)
    {
        Console.WriteLine("Por favor, ingresa el 1er número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ahora a continuación, ingresa el 2do número:");
        int numero2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Por favor, ingresa el 3er número:");
        int numero3 = int.Parse(Console.ReadLine());
    

        //Usamos if para hacer la comparación de números
        if (numero1 >= numero2 && numero1 >= numero3)
        {
            Console.WriteLine("El número mayor de los que ingresaste es: " + numero1);
        }

        else if (numero2 > numero1 && numero2 > numero3)
        {
            Console.WriteLine("El número mayor de los que ingresaste es: " + numero2);
        }
        else
        {
            Console.WriteLine("El número mayor de los que ingresaste es: " + numero3);
        }
    }
}
