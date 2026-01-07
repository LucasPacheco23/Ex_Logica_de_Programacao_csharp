// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI = CultureInfo.InvariantCulture;

int distancia;
double combusGasto, consumo;

Console.Write("Distancia percorrida: ");
distancia = int.Parse(Console.ReadLine());
Console.Write("Combustível gasto: ");
combusGasto = double.Parse(Console.ReadLine(), CI);

consumo = distancia / combusGasto;

Console.WriteLine("Consumo medio = " + consumo.ToString("F3", CI));
