using System;

class Salario
{
    static void Main()
    {
        Console.WriteLine("Bienvenido a la Calculadora de Salarios de Trabajadores :D!");

        //Pedir datos al usuario
        //Ingresa salario base.   Uso double para poder ingresar salario con decimales
        Console.Write("Por favor, introduce el salario base: ");
        double salarioBase = Convert.ToDouble(Console.ReadLine());

        //Ingresar horas trabajadas.   Uso int porque no admito horas con decimales, sino horas enteras
        Console.Write("Escribe  el número de horas trabajadas en la semana: ");
        int horasTrabajadas = Convert.ToInt32(Console.ReadLine());

        //Calcular salario total
        double salarioTotal;
        

        if (horasTrabajadas <= 40)
        {
            // Trabajo menos de 40 hrs, solo muestra salario base
            salarioTotal = salarioBase;
        }
        else
        {
        
        // Si trabajó más de 40 horas, se agregan horas extra
        //Ingresar costo por hora extra.   Uso double porque admite decimales en el costo
        Console.Write("Ahora, indica el costo por hora extra: ");
        double costoHoraExtra = Convert.ToDouble(Console.ReadLine());            

            
        int horasExtras = horasTrabajadas - 40;
        salarioTotal = salarioBase + (horasExtras * costoHoraExtra);
        }

        //Mostrar resultado final al usuario
        Console.WriteLine();
        Console.WriteLine("Tu salario total es de: $" + salarioTotal);
    }
}
