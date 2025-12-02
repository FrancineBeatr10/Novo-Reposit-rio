//AULA 10


//1. Crie um programa que peça ao usuário uma senha. O programa deve permitir até 3 tentativas. 
//-A senha correta é "12345". 
//-Se o usuário digitar a senha correta E tiver mais de 18 anos (idade informada previamente), o acesso é liberado. 
////-Caso contrário, o programa informa que o acesso foi negado. 

const string SENHA_CORRETA = "12345";

const int IDADE_MINIMA = 18;

bool acessoLiberado = false;


// Pedir idade uma vez 

Console.WriteLine("Digite sua Idade:");

int idade = int.Parse(Console.ReadLine());


// Loop com for para as 3 tentativas de senha 

for (int tentativa = 1; tentativa <= 3; tentativa++)
{
    Console.WriteLine($"Digite a senha (Tentativa {tentativa} de 3):");
    string senhaDigitada = Console.ReadLine();
    if (senhaDigitada == SENHA_CORRETA)
    {
        // Senha correta, agora verifica a idade 

        if (idade >= IDADE_MINIMA)

        {

            Console.WriteLine("Acesso liberado!");

            acessoLiberado = true;

            break; // Sai do loop se acesso for liberado 

        }

        else

        {

            Console.WriteLine("Acesso negado. Idade insuficiente para acesso.");

            break;

            // Sai do loop mesmo com senha correta mas idade insuficiente 

        }

    }

    else

    {

        // Senha incorreta 

        if (tentativa < 3)

        {

            Console.WriteLine("Senha incorreta. Tente novamente.");

        }

        else

            Console.WriteLine("Acesso negado. Número máximo de tentativas excedido.");

    }

}



//2. Peça ao usuário um número inteiro positivo. O programa deve imprimir todos os números de 1 até esse número. 
//-Para cada número, informe se ele é par ou ímpar. 
//-Se o número for par e múltiplo de 5 ao mesmo tempo, destaque com a mensagem "Par e múltiplo de 5". 

//Exercício 2 



// 1. PEDIR O NÚMERO AO USUÁRIO 

Console.WriteLine("Digite um número inteiro positivo:");

int numero = int.Parse(Console.ReadLine());



// 2. VERIFICAR SE O NÚMERO É VÁLIDO 

if (numero <= 0)

{

    Console.WriteLine("Número inválido! Digite um número maior que zero.");

    return; // Encerra o programa se o número for inválido 

}



// 3. LOOP PARA VERIFICAR CADA NÚMERO DE 1 ATÉ O NÚMERO DIGITADO 

for (int i = 1; i <= numero; i++)

{

    // 4. VERIFICAR SE É PAR E MÚLTIPLO DE 5 AO MESMO TEMPO 

    if (i % 2 == 0 && i % 5 == 0)

    {

        Console.WriteLine($"{i} - Par e múltiplo de 5");

    }

    // 5. VERIFICAR SE É APENAS PAR 

    else if (i % 2 == 0)

    {

        Console.WriteLine($"{i} - Par");

    }

    // 6. SE NÃO FOR PAR, ENTÃO É ÍMPAR 

    else

    {

        Console.WriteLine($"{i} - Ímpar");

    }

}


//3. Simule uma caixa registradora simples. 
//-O programa deve pedir o valor de cada produto até que o usuário digite 0 para encerrar. 
//-Ao final, mostre o total da compra. 
//-Se o total for maior que R$ 100 OU o cliente tiver um cupom de desconto (informado como CUPOM10),
//aplique 10% de desconto. 

const string CUPOM10 = "CUPOM10";
double valor = -1;
double total = 0;

while (valor != 0)
{
    Console.WriteLine("Insira o valor do produto:");
    valor = double.Parse(Console.ReadLine());
    if (valor > 0)
    {
        total += valor;
    }
}

Console.WriteLine("Insira o cupom de desconto:");
string cupom = Console.ReadLine();

if (cupom == CUPOM10 || total > 100)
{
    Console.WriteLine("O valor total com 10% de desconto é R$ " + (total * 0.9));
}
else
{
    Console.WriteLine("O valor total é R$ " + total);
}