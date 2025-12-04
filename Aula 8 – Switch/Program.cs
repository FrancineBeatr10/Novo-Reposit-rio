//Aula 8 – Switch 

int BC = 0;

int BM = 0;

int PG = 0;

int PQ = 0;

int BW = 0;



string usuário1 = " ";

string usuário2 = " ";

string usuário3 = " ";



usuário1 = Console.ReadLine();

usuário2 = Console.ReadLine();

usuário3 = Console.ReadLine();



Console.WriteLine("Vote apenas em um!")

Console.WriteLine("BC - Bolo de cenoura");

Console.WriteLine("BM - Bolo de milho");

Console.WriteLine("PG - Petit gateau");

Console.WriteLine("PQ - Pão de queijo");

Console.WriteLine("BW - Brownie");



switch (usuário1)

{

    case "BC":

        BC++;

        Console.WriteLine("Você votou em Bolo de cenoura");

        break;



    case "BM":

        BM++;

        Console.WriteLine("Você votou em Bolo de milho");

        break;



    case "PG":

        PG++;

        Console.WriteLine("Você votou em Petit Gateau");

        break;



    case "PQ":

        PQ++;

        Console.WriteLine("Você votou em Pão de queijo");

        break;



    case "BW":

        BW++;

        Console.WriteLine("Você votou em Brownie");

        break;



    default:

        Console.WriteLine(" ");

        break;

}





switch (usuário2)

{

    case "BC":

        BC++;

        Console.WriteLine("Você votou em Bolo de cenoura");

        break;



    case "BM":

        BM++;

        Console.WriteLine("Você votou em Bolo de milho");

        break;



    case "PG":

        PG++;

        Console.WriteLine("Você votou em Petit Gateau");

        break;



    case "PQ":

        PQ++;

        Console.WriteLine("Você votou em Pão de queijo");

        break;



    case "BW":

        BW++;

        Console.WriteLine("Você votou em Brownie");

        break;



    default:

        Console.WriteLine(" ");

        break;

}







switch (usuário3)

{

    case "BC":

        BC++;

        Console.WriteLine("Você votou em Bolo de cenoura");

        break;



    case "BM":

        BM++;

        Console.WriteLine("Você votou em Bolo de milho");

        break;



    case "PG":

        PG++;

        Console.WriteLine("Você votou em Petit Gateau");

        break;



    case "PQ":

        PQ++;

        Console.WriteLine("Você votou em Pão de queijo");

        break;



    case "BW":

        BW++;

        Console.WriteLine("Você votou em Brownie");

        break;



    default:

        Console.WriteLine(" ");

        break;

}





Console.WriteLine("Bolo de cenoura teve quantidade de votos   " + BC);

Console.WriteLine("Bolo de milho teve quantidade de votos    " + BM);

Console.WriteLine("Petit gateau teve quantidade de votos    " + PG);

Console.WriteLine("Pão de queijo teve quantidade de votos    " + PQ);

Console.WriteLine("Brownie teve quantidade de votos    " + BW);
