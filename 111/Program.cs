// See https://aka.ms/new-console-template for more information
int GrupoA = 0;
int GrupoB = 0;
int GrupoC = 0;
int totalAlunos = 0;
Console.WriteLine("Digite o numero de alunos: ");
int nota = int.Parse(Console.ReadLine());
while (nota != -1) 
{
    if (nota < 10){GrupoA++;
        Console.WriteLine("Grupo A:"); 
    } 
    else if (nota < 15) { GrupoB++;
        Console.WriteLine("Grupo B:");
    }
    else { GrupoC++;
        Console.WriteLine("Grupo C:"); 
    }
    totalAlunos++;
    Console.WriteLine("Digite a sua nota novamente: "); 
    nota = int.Parse(Console.ReadLine()); }
double porcentagem = (GrupoA / totalAlunos) * 100 + (GrupoB / totalAlunos) * 100 + (GrupoC / totalAlunos) * 100;
Console.WriteLine($"O resultado total foi de: {porcentagem}");