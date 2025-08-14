/*using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = 4;
        int c = 2;
        int d = a + b * c;
        Console.WriteLine(d);
    }

}
*/

using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = 4;
        int c = 2;
        int d = (a + b) - 6 * c + (12 * 4) / 3 + 12;
        Console.WriteLine(d);
    }
}




/* class Program
{
    static void Main(string[] args)
    {
        // Este es el código que se ejecutará
        Console.WriteLine("Hola, Mundo desde C#");

        // Espera a que el usuario presione una tecla antes de cerrar la ventana
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
*/



/*
using System;

class Suma
{
    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int num2 = int.Parse(Console.ReadLine());

        int suma = num1 + num2;
        Console.WriteLine("Resultado: " + suma);
    }
}
*/



/*
using System;
class Program
{
    static void Main(string[] args)
    {
        // 1. Mostrar un mensaje para pedir el primer número al usuario.
        Console.WriteLine("Bienvenido a la Calculadora en C#");
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Ingresa el primer número:");

        // 2. Leer el texto que el usuario escribe y guardarlo en una variable 'string'.
        string numeroComoTexto1 = Console.ReadLine();

        // 3. Convertir ese texto a un número de tipo 'double' para poder operar.
        // El método double.Parse() es el que hace la conversión.
        double numero1 = double.Parse(numeroComoTexto1);

        // 4. Repetir el proceso para el segundo número.
        Console.WriteLine("Ingresa el segundo número:");
        string numeroComoTexto2 = Console.ReadLine();
        double numero2 = double.Parse(numeroComoTexto2);

        // 5. Realizar la operación de suma.
        double resultadoSuma = numero1 + numero2;

        // 6. Mostrar el resultado final en la consola.
        // Usamos una sintaxis especial para combinar texto con el valor de la variable.
        Console.WriteLine($"El resultado de la suma es: {resultadoSuma}");

        // 7. Esperar a que el usuario presione una tecla antes de cerrar.
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
*/


/*
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Bienvenido a la Calculadora C#");
        Console.WriteLine("-----------------------------");

        // 1. Pedir y leer el primer número, convirtiéndolo de string a double en una sola línea.
        // El programa lee el texto y, de inmediato, lo convierte a un número.
        Console.WriteLine("Ingresa el primer número:");
        double numero1 = double.Parse(Console.ReadLine());

        // 2. Repetir el proceso para el segundo número.
        Console.WriteLine("Ingresa el segundo número:");
        double numero2 = double.Parse(Console.ReadLine());

        // 3. Realizar la operación de suma.
        double resultadoSuma = numero1 + numero2;

        // 4. Mostrar el resultado final.
        Console.WriteLine($"El resultado de la suma es: {resultadoSuma}");

        // 5. Esperar a que el usuario presione una tecla antes de cerrar.
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
*/


