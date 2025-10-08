using System;

class Program
{
    
    static string CifrarCesar(string texto, int clave)
    {
        string resultado = "";

        foreach (char caracter in texto)
        {
            if (char.IsLetter(caracter))
            {
                char baseLetra = char.IsUpper(caracter) ? 'A' : 'a';
                
                char letraCifrada = (char)(((caracter - baseLetra + clave) % 26 + 26) % 26 + baseLetra);
                resultado += letraCifrada;
            }
            else
            {
                
                resultado += caracter;
            }
        }

        return resultado;
    }

    
    static string DescifrarCesar(string texto, int clave)
    {
        return CifrarCesar(texto, -clave);
    }

    static void Main()
    {
        Console.WriteLine("=== CIFRADO CÉSAR ===");
        Console.Write("Ingrese el mensaje original: ");
        string mensaje = Console.ReadLine();

        Console.Write("Ingrese la clave numérica (entero): ");
        int clave = int.Parse(Console.ReadLine());

        
        string mensajeCifrado = CifrarCesar(mensaje, clave);
        Console.WriteLine($"\nMensaje encriptado: {mensajeCifrado}");

        string mensajeDescifrado = DescifrarCesar(mensajeCifrado, clave);
        Console.WriteLine($"Mensaje desencriptado: {mensajeDescifrado}");

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
