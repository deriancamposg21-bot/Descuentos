using System;

class ejemplo
{
    static void Main(string[] args)
    {
        double c1, c2, desc, tot, totalFinal;

        Console.WriteLine("Bienvenido a su administrador de descuentos");

        Console.WriteLine("Ingrese su primera compra:");
        c1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su segunda compra:");
        c2 = double.Parse(Console.ReadLine());

        tot = c1 + c2;
        Console.WriteLine("Su total de compra es: $" + tot);

        desc = 0;

        if (tot >= 100)
        {
            desc = tot * 0.10;
            Console.WriteLine("Felicidades, califica para un descuento del 10%.");
        }

        totalFinal = tot - desc;

        Console.WriteLine("Su descuento es de: $" + desc);
        Console.WriteLine("El total a pagar es: $" + totalFinal);
    }
}