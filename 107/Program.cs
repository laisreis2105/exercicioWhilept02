// See https://aka.ms/new-console-template for more information
Console.Write("Digite o número da tabuada: ");
int numero = int.Parse(Console.ReadLine());
Console.Write("Digite até qual multiplicador deseja calcular: ");
int limite = int.Parse(Console.ReadLine());
int contador = 1;
while (contador <= limite) { Console.WriteLine(numero + " x " + contador + " = " + (numero * contador)); contador = contador + 1; ; }
