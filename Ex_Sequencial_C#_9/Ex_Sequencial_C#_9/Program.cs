// See https://aka.ms/new-console-template for more information
using System.Globalization;

CultureInfo CI  = CultureInfo.InvariantCulture;

int duracao, hora, min, seg, resto;

Console.Write("Digite a duracao em segundos: ");
duracao = int.Parse(Console.ReadLine());

hora = duracao / 3600;
resto = duracao % 3600;
min = resto / 60;
seg = resto % 60;

Console.WriteLine(hora + ":" + min + ":" + seg);
