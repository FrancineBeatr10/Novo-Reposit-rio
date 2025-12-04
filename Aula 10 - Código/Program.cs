//////Aula 10 - Código


//////Exercício 1   

////const string SENHA_CORRETA = "12345";

////const int IDADE_MINIMA = 18;

////bool acessoLiberado = false;



////// Pedir idade uma vez 

////Console.WriteLine("Digite sua Idade:");

////int idade = int.Parse(Console.ReadLine());


////// Loop com for para as 3 tentativas de senha 

////for (int tentativa = 1; tentativa <= 3; tentativa++)

////{

////    Console.WriteLine($"Digite a senha (Tentativa {tentativa} de 3):");

////    string senhaDigitada = Console.ReadLine();



////    if (senhaDigitada == SENHA_CORRETA)

////    {

////        // Senha correta, agora verifica a idade 

////        if (idade >= IDADE_MINIMA)

////        {

////            Console.WriteLine("Acesso liberado!");

////            acessoLiberado = true;

////            break; // Sai do loop se acesso for liberado 

////        }

////        else

////        {

////            Console.WriteLine("Acesso negado. Idade insuficiente para acesso.");

////            break;

////            // Sai do loop mesmo com senha correta mas idade insuficiente 

////        }

////    }

////    else

////    {

////        // Senha incorreta 

////        if (tentativa < 3)

////        {

////            Console.WriteLine("Senha incorreta. Tente novamente.");

////        }

////        else

////            Console.WriteLine("Acesso negado. Número máximo de tentativas excedido.");

////    }

////}


////Exercício 2 



//// 1. PEDIR O NÚMERO AO USUÁRIO 

//Console.WriteLine("Digite um número inteiro positivo:");

//int numero = int.Parse(Console.ReadLine());



//// 2. VERIFICAR SE O NÚMERO É VÁLIDO 

//if (numero <= 0)

//{

//    Console.WriteLine("Número inválido! Digite um número maior que zero.");

//    return; // Encerra o programa se o número for inválido 

//}



//// 3. LOOP PARA VERIFICAR CADA NÚMERO DE 1 ATÉ O NÚMERO DIGITADO 

//for (int i = 1; i <= numero; i++)

//{

//    // 4. VERIFICAR SE É PAR E MÚLTIPLO DE 5 AO MESMO TEMPO 

//    if (i % 2 == 0 && i % 5 == 0)

//    {

//        Console.WriteLine($"{i} - Par e múltiplo de 5");

//    }

//    // 5. VERIFICAR SE É APENAS PAR 

//    else if (i % 2 == 0)

//    {

//        Console.WriteLine($"{i} - Par");

//    }

//    // 6. SE NÃO FOR PAR, ENTÃO É ÍMPAR 

//    else

//    {

//        Console.WriteLine($"{i} - Ímpar");

//    }

//}