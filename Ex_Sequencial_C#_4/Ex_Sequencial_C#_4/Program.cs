// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI  = CultureInfo.InvariantCulture;

int quant;
double valor, dinheiro, troco;

Console.Write("Preço unitário do produto: ");
valor = double.Parse(Console.ReadLine(),CI);
Console.Write("Quantidade comprada: ");
quant = int.Parse(Console.ReadLine());
Console.Write("Dinheiro recebido: ");
dinheiro = double.Parse(Console.ReadLine(), CI);

troco = dinheiro - (valor * quant);

Console.WriteLine("Troco: " + troco.ToString("F2", CI));
