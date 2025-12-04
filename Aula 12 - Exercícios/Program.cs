////02.Operações Matemáticas->Fácil
////  - Solicite dois números inteiros ao usuário. ok
////  - Armazene-os em variáveis. ok
////  - Calcule e exiba a soma, subtração, multiplicação e divisão. 

//Console.WriteLine("Insira dois números inteiros:");

//double n1 = double.Parse(Console.ReadLine());
//double n2 = double.Parse(Console.ReadLine());

//Console.WriteLine("a soma destes dois números é  " + (n1 + n2));
//Console.WriteLine("a subtração deste dois número é " + (n1 - n2));
//Console.WriteLine("a multiplicação deste dois número é " + (n1 * n2));
//Console.WriteLine("a divisão deste dois número é " + (n1 / n2));



//05.Laço de Repetição(for) -> Fácil
// - Crie um programa que exiba todos os números de 1 a 20 usando for. 

//int numero = 1;

//for (int i = 1; i <= 20; i++)
//{
//    Console.WriteLine(i);
//}



//10.Média de Notas -> Médio 
//    Solicite ao usuário 4 notas (armazenadas em uma lista). 
//    Calcule a média. 
//    Use if/else para informar se o aluno está aprovado (média ≥ 7) ou reprovado. 

//Console.WriteLine("digite suas 4 notas");
//double n1 = double.Parse(Console.ReadLine());
//double n2 = double.Parse(Console.ReadLine());
//double n3 = double.Parse(Console.ReadLine());
//double n4 = double.Parse(Console.ReadLine());
//const int md = 4;

//List<double> notas = new List<double> { n1, n2, n3, n4 };
//Console.WriteLine($"Tem {notas.Count} de notas");
//double media = (n1 + n2 + n3 + n4) / md;
//Console.WriteLine("Sua média é " + media);

//if (media >= 7)
//{
//    Console.WriteLine("Portanto... Aprovado!");
//}
//else
//{
//    Console.WriteLine("Portanto...Reprovado, Hihi");
//}


////09.Lista com Inteiros -> Médio 
////  -  Crie uma lista de números inteiros. 
////  -  Peça ao usuário para digitar 5 números e armazene-os na lista. 
////  -  Exiba o maior e o menor número digitado. 

//Console.WriteLine("Digite 5 numeros INTEIROS!!!!");
//int n1 = int.Parse(Console.ReadLine());
//int n2 = int.Parse(Console.ReadLine());
//int n3 = int.Parse(Console.ReadLine());
//int n4 = int.Parse(Console.ReadLine());
//int n5 = int.Parse(Console.ReadLine());

// int maior = int.MinValue;
// int menor = int.MaxValue;


//List<int> numeros = new List<int> { n1, n2, n3, n4, n5 };
//Console.WriteLine($"Tem {numeros.Count} itens na lista de numeros inteiros");

//for (int i = 0; i < numeros.Count; i++)
//{
//    if (numeros[i] > maior)
//    {
//        maior = numeros[i];
//    }

//    if (numeros[i] < menor)
//    {
//        menor = numeros[i];
//    }
//}

//    Console.WriteLine("O maior numero da lista é  " + maior );
//Console.WriteLine("O menor numero da lista é  " + menor );





////03.Estrutura de Decisão(if/else) -> Fácil
////    Peça ao usuário um número inteiro. 
////    Informe se ele é múltiplo de 3, de 5 ou de ambos. 

//Console.WriteLine("Insira um número inteiro");
//int n = int.Parse(Console.ReadLine());
//bool multiplo3 = n % 3 == 0;
//bool multiplo5 = n % 5 == 0;

//if (multiplo3 && multiplo5)
//{
//    Console.WriteLine("Número é multiplo de 3 e 5");

//}
//else if (multiplo5)
//{
//    Console.WriteLine("Número é multiplo de 5");
//}
//else if (multiplo3)
//{
//    Console.WriteLine("Número é multiplo de 3");
//}
//else
//{
//    Console.WriteLine("Número NAO é múltiplo nem de 5, nem de 3");
//}



//04.Estrutura de Decisão(switch) -> Fácil
//    Solicite ao usuário um número de 1 a 7. 
//    Exiba o dia da semana correspondente (1 = Domingo, 2 = Segunda, etc.). 

//Console.WriteLine("Informe um numero entre 1 e 7: ");
//int n = int.Parse(Console.ReadLine());

//switch (n)
//{
//    case 1:
//        Console.WriteLine("Domingo");
//        break;

//    case 2:
//        Console.WriteLine("Segunda");
//        break;
//    case 3:
//        Console.WriteLine("Terça");
//        break;
//    case 4:
//        Console.WriteLine("Quarta");
//        break;
//    case 5:
//        Console.WriteLine("Quinta");
//        break;
//    case 6:
//        Console.WriteLine("Sexta");
//        break;
//    case 7:
//        Console.WriteLine("Sábado");
//        break;
//    default:
//        Console.WriteLine("Inválido");
//        break;
//}


////08.Lista Simples(Array)->Médio
////    Crie um programa que armazene 5 nomes em um array. 
////    Depois, exiba todos os nomes na tela. 

//const int cinco = 5;

//string[] nomes = new string[cinco];
//for (int i = 0; i < cinco; i++)
//{
//    Console.WriteLine("insira um name");
//    nomes[i] = Console.ReadLine();
//}
//for (int i = 0; i < nomes.Length; i++)
//{
//    Console.WriteLine(nomes[i]);
//}


////09.

//List<int> numeros = new List<int> ();
//for (int i = 0; i< 5; i++)
//{
//    Console.WriteLine("Insira um número inteiro:  ");
//    int numero = int.Parse (Console.ReadLine());
//    numeros.Add(numero);
//}
//int maior = int.MinValue;
//int menor = int.MaxValue;

//for (int i = 0; i < numeros.Count; i++)
//{
//    if(numeros[i] > maior)
//    {
//        maior = numeros[i];
//    }

//    if (numeros[i] < menor)
//    {
//        menor = numeros[i];
//    }
//}
//Console.WriteLine("O maior numero eh:   " + maior);
//Console.WriteLine("O menor numero eh:   " +  menor);



//10 


//List<double> notas = new List<double>();
//int totalDeNotas = 4;
//for (int i = 0; i < totalDeNotas; i++)
//{
//    Console.WriteLine($"Digite a nota {i + 1}:");
//    double nota = Convert.ToDouble(Console.ReadLine());
//    notas.Add(nota);
//}
//double soma = 0;
//for (int i = 0; i < totalDeNotas; i++)
//{
//    soma += notas[i];
//}
//double media = soma / totalDeNotas;
//Console.WriteLine($"A média das notas é: {media}");
//if (media >= 7)
//{
//    Console.WriteLine("Aluno aprovado.");
//}
//else
//{
//    Console.WriteLine("Aluno reprovado.");
//}


//01

//Console.WriteLine("Qual a temperatura em graus Celsius");
//double tempC = double.Parse(Console.ReadLine());
//double tempF = (tempC * 9 / 5) + 32;

//Console.WriteLine("A temperatura em Fahrenheit é:  " +  tempF);


//07

//Console.WriteLine("Escreva uma palavra:   ");
//string palavra = Console.ReadLine().ToLower();

//int totalVogais = 0;

//for (int i = 0; i < palavra.Length; i++)
//{
//    char letra = palavra[i];
//    if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u')
//    {        
//        totalVogais++;
//    }
//}
//Console.WriteLine(totalVogais);



////PALINDROMO
//// ARARA
//// KAIAK
//// OVO

//Console.WriteLine("Insira uma palavra:  ");
//string palavra = Console.ReadLine().ToLower();
//string palavraInvertida = "";

//for (int i = palavra.Length - 1; i>= 0; i--)
//{
//    palavraInvertida += palavra[i];
//}
//if (palavraInvertida == palavra)
//{
//    Console.WriteLine("Palindromo");
//}
//else
//{
//    Console.WriteLine("É só uma palavra mesmo.");
//}

