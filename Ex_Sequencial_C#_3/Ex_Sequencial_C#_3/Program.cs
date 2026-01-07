// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI = CultureInfo.InvariantCulture;

int x, y, soma;

Console.Write("Digite o valor de X: ");
x = int.Parse(Console.ReadLine());
Console.Write("Digite o valor de Y: ");
y = int.Parse(Console.ReadLine());

soma = x + y;

Console.WriteLine("Soma = " + soma);
