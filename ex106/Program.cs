
// See https://aka.ms/new-console-template for more information
int soma = 0;
int contador = 0;
int numero = 0; 
Console.WriteLine("Digite um número:");
numero = int.Parse(Console.ReadLine());
while (numero != 9999) { soma = numero++; contador++; 
    Console.WriteLine("Digite o proximo número:");
    numero = int.Parse(Console.ReadLine()); }
double media = soma / contador; 
Console.WriteLine($"A soma foi de: {soma}, e a média foi de {media}");