// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI  = CultureInfo.InvariantCulture;

String nome;
Double valor, salario;
int horas;

Console.Write("Nome: ");
nome = Console.ReadLine();
Console.Write("Valor por hora: ");
valor = double.Parse(Console.ReadLine(), CI);
Console.Write("Horas trabalhadas: ");
horas = int.Parse(Console.ReadLine());

salario = valor * horas;

Console.WriteLine("O pagamento para " + nome + " deve ser " + salario.ToString("F2", CI));
