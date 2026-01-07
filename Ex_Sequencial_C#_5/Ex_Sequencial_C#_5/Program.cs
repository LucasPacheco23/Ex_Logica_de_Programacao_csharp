// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI  = CultureInfo.InvariantCulture;

double r, area;

Console.Write("Digite o valor do raio do circulo: ");
r = double.Parse(Console.ReadLine(), CI);

area = 3.14159 * Math.Pow(r, 2);

Console.WriteLine("Area = " + area.ToString("F3", CI));

