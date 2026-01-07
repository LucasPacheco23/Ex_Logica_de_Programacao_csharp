// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI  = CultureInfo.InvariantCulture;

double a, b, c, x1, x2, delta;

Console.Write("Coeficiente a: ");
a = double.Parse(Console.ReadLine(), CI);
Console.Write("Coeficiente b: ");
b = double.Parse(Console.ReadLine(), CI);
Console.Write("Coeficiente c: ");
c = double.Parse(Console.ReadLine(), CI);

delta = Math.Pow(b, 2) - 4 * a * c;

if (delta < 0 || a == 0)
{
    Console.WriteLine("Esta equacao nao possui raizes reais");
}
else
{
    x1 = (-b + Math.Sqrt(delta)) / (2.0 * a);
    x2 = (-b - Math.Sqrt(delta)) / (2.0 * a);

    Console.WriteLine("X1 = " + x1.ToString("F4", CI));
    Console.WriteLine("X2 = " + x2.ToString("F4", CI));
}