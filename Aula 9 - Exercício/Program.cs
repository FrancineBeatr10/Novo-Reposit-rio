
//1. Tabuada: Faça um programa que receba um número e, usando laços de repetição,calcule e
//mostre a tabuada desse número. 

Console.WriteLine("Insira um número.");
int numero = int.Parse(Console.ReadLine());

for (int i = 1; i <11; i++)
{
    Console.WriteLine($"{numero} x {i} = {numero * i}");
}

//2. Validação de Nota: Faça um programa que peça uma nota entre zero e dez.
//Mostre uma mensagem caso o valor seja inválido e continue pedindo até que
//o usuário informe um valor válido.

int nota;

Console.WriteLine("Digite uma nota entre 0 e 10:");

nota = int.Parse(Console.ReadLine());

while (nota < 0 || nota > 10)

{

    Console.WriteLine("Valor inválido! Digite novamente:");

    nota = int.Parse(Console.ReadLine());

}

Console.WriteLine("Nota válida: " + nota);


//3. Controle de peso: Faça um programa que receba a idade e o peso de sete pessoas. Calcule e mostre:
//A quantidade de pessoas com mais de 90 quilos;
//A média das idades das sete pessoas; 

int qtdMais90 = 0;

int somaIdades = 0;

for (int i = 1; i <= 7; i++)

{

    Console.WriteLine($"Pessoa {i}: Digite a idade:");

    int idade = int.Parse(Console.ReadLine());


    Console.WriteLine($"Pessoa {i}: Digite o peso:");

    double peso = double.Parse(Console.ReadLine());




    somaIdades += idade;




    if (peso > 90) // condição simples 

    {

        qtdMais90++;

    }

}


double mediaIdades = somaIdades / 7.0;

Console.WriteLine($"Quantidade de pessoas com mais de 90 kg: {qtdMais90}");

Console.WriteLine($"Média das idades: {mediaIdades:F2}"); 


