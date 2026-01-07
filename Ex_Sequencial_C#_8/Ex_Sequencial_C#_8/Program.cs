// See https://aka.ms/new-console-template for more information
using System.Globalization;
using System.Xml;

CultureInfo CI  = CultureInfo.InvariantCulture;

double a, b, c, area1, area2, area3;

Console.Write("Digite a medida A: ");
a = double.Parse(Console.ReadLine(), CI);
Console.Write("Digite a medida B: ");
b = double.Parse(Console.ReadLine(), CI);
Console.Write("Digite a medida C: ");
c = double.Parse(Console.ReadLine(), CI);

area1 = a * a;
area2 = (a * b) / 2;
area3 = (a + b) * c / 2;

Console.WriteLine("AREA DO QUADRADO = " + area1.ToString("F4", CI));
Console.WriteLine("AREA DO TRIANGULO = " + area2.ToString("F4", CI));
Console.WriteLine("AREA DO TRAPEZIO = " + area3.ToString("F4", CI));
