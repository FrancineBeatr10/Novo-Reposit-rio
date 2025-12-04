//////Aula 10 – Correção 

////Exercício 1 

////Console.WriteLine("Insira um número inteiro:");

////string entradaUsuario = Console.ReadLine();



////bool valido = int.TryParse(entradaUsuario, out int numero);



////if (valido)

////{

////    for (int contador = 1; contador <= 10; contador++)

////    {

////        Console.WriteLine(contador + " * " + numero + " = " + (contador * numero));

////    }

////}

////else

////{

////    Console.WriteLine("O valor inserido não é um número inteiro.");

////}


////Exercício 2 



////bool invalido = true;



////while (invalido)

////{

////    Console.WriteLine("Insira sua nota (ENTRE 0 e 10):");

////    string entradaUsuario = Console.ReadLine();

////    bool valido = int.TryParse(entradaUsuario, out int nota);



////    invalido = !valido || nota < 0 || nota > 10;



////    if (invalido)

////    {

////        Console.WriteLine("Informe uma nota válida");

////    }

////    else

////    {

////        Console.WriteLine(nota + " é uma nota válida.");

////    }

////    Console.WriteLine("---");

////}

//Exercício 3 

 

//bool invalido = true;



//while (invalido)

//{

//    Console.WriteLine("Insira sua nota (ENTRE 0 e 10):");

//    string entradaUsuario = Console.ReadLine();

//    bool valido = int.TryParse(entradaUsuario, out int nota);



//    invalido = !valido || nota < 0 || nota > 10;



//    if (invalido)

//    {

//        Console.WriteLine("Informe uma nota válida");

//    }

//    else

//    {

//        Console.WriteLine(nota + " é uma nota válida.");

//    }

//    Console.WriteLine("---");

//}

