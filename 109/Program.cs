// See https://aka.ms/new-console-template for more information
int qpares = 0;
int qimpares = 0; 
Console.WriteLine("Digite um numero:"); 
int numero = int.Parse(Console.ReadLine());
while (numero != 9999)
{ if (numero % 2 == 0) { qpares++; }
    else { qimpares++; 
        Console.WriteLine("Digite o proximo número:"); 
    }
    Console.WriteLine("Digite um numero:");
    numero = int.Parse(Console.ReadLine());
}
Console.WriteLine($"O total de números paras foi de : {qpares} e o de impares foi de{qimpares}");
