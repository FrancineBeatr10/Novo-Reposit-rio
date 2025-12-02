//Aula 9 - While, do while, for, count
// Atividade utilizar For ou Do while para repetição da repetição da votação por 5x.


const string AMARELO = "AMARELO";
const string AZUL = "AZUL";
const string VERDE = "VERDE";

const string MSG_VOTO = "Qual é o seu voto? (AMARELO, AZUL ou VERDE)";

string voto;

int votosAmarelo = 0;
int votosVerde = 0;
int votosAzul = 0;
int abs = 0;


for (int count = 0; count < 5; count++)
{
    Console.WriteLine(MSG_VOTO);
    voto = Console.ReadLine();

    switch (voto)
    {
        case AMARELO:
            votosAmarelo++;
            break;
        case AZUL:
            votosAzul++;
            break;
        case VERDE:
            votosVerde++;
            break;
        default:
            abs++;
            break;
    }
}


// Resultado
int vencedor = 0;

if (vencedor < votosAmarelo)
{
    vencedor = votosAmarelo;
}

if (vencedor < votosAzul)
{
    vencedor = votosAzul;
}

if (vencedor < votosVerde)
{
    vencedor = votosVerde;
}

if (vencedor < abs)
{
    vencedor = abs;
}

if (vencedor == votosAmarelo)
{
    Console.WriteLine("O Amarelo é o vencedor.");
}

if (vencedor == votosAzul)
{
    Console.WriteLine("O Azul é o vencedor.");
}

if (vencedor == votosVerde)
{
    Console.WriteLine("O Verde é o vencedor.");
}

if (vencedor == abs)
{
    Console.WriteLine("Não há vencedor dado o número de abstenções.");
}



//1. Tabuada: Faça um programa que receba um número e, usando laços de repetição,calcule e
//mostre a tabuada desse número. 

Console.WriteLine("Insira um número.");
double N1 = double.Parse(Console.ReadLine());

for(int i = 1; i < N1; i++)
{
    Console.WriteLine($ "´numero} x {i} = numero * 1}");
}









//2. Validação de Nota: Faça um programa que peça uma nota entre zero e dez.
//Mostre uma mensagem caso o valor seja inválido e continue pedindo até que o usuário informe um valor válido.

//3. Controle de peso: Faça um programa que receba a idade e o peso de sete pessoas. Calcule e mostre:
//A quantidade de pessoas com mais de 90 quilos;
//A média das idades das sete pessoas; 

