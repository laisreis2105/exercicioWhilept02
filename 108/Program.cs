// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite o primeiro número:");
int numero1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo número: ");
int numero2 = int.Parse(Console.ReadLine());
int qciente = 0;
int resto = numero1;
while (resto >= numero2) { resto--; qciente++; }
Console.WriteLine($"O quociente é {qciente}, e o resto foi de {resto}");