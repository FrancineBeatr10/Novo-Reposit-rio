////////Aula 11 - Correção 

//////Exercício 1  



//////const string SENHA_CORRETA = "12345";



//////Console.WriteLine("Insira a sua idade (inteiro):");

//////bool idadeValida = int.TryParse(Console.ReadLine(), out int idade);



//////if (!idadeValida)

//////{

//////    Console.WriteLine("Idade inválida!");

//////}

//////else

//////{

//////    int tentativas = 0;

//////    string senha;



//////    do

//////    {

//////        tentativas++;

//////        Console.WriteLine("Insira a senha: (tentativa " + tentativas + ")");

//////        senha = Console.ReadLine();



//////        if (senha == SENHA_CORRETA && idade >= 18)

//////        {

//////            Console.WriteLine("Acesso liberado...");

//////        }

//////        else

//////        {

//////            Console.WriteLine("Acesso negado...");

//////        }

//////    } while (tentativas < 3 && senha != SENHA_CORRETA);

//////}

////Exercício 2  



////Console.WriteLine("Insira um numero inteiro e positivo:");

////bool inteiro = int.TryParse(Console.ReadLine(), out int numero);



////if (inteiro && numero > 0)

////{

////    for (int contador = 1; contador <= numero; contador++)

////    {

////        bool par = contador % 2 == 0;

////        bool multiplu5 = contador % 5 == 0;



////        if (par && multiplu5)

////        {

////            Console.WriteLine(contador + " é par e múltiplo de 5.");

////        }

////        else if (par && !multiplu5)

////        {

////            Console.WriteLine(contador + " é par.");

////        }

////        else

////        {

////            Console.WriteLine(contador + " é ímpar.");

////        }

////    }

////}

////else

////{

////    Console.WriteLine("O número informado não é válido");

////}


//Exercício 3 

 

//const string CUPOM10 = "CUPOM10";

//double valor = -1;

//double total = 0;



//while (valor != 0)

//{

//    Console.WriteLine("Insira o valor do produto:");

//    valor = double.Parse(Console.ReadLine());

//    if (valor > 0)

//    {

//        total += valor;

//    }

//}



//Console.WriteLine("Insira o cupom de desconto:");

//string cupom = Console.ReadLine();



//if (cupom == CUPOM10 || total > 100)

//{

//    Console.WriteLine("O valor total com 10% de desconto é R$ " + (total * 0.9));

//}

//else

//{

//    Console.WriteLine("O valor total é R$ " + total);

//}



