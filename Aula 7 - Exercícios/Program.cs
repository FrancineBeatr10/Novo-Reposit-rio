//Aula 7 - Exercícios 

// 1. Ler um número inteiro e exibir o valor do dobro. 



Console.WriteLine("Insira um segundo número inteiro");

int N1 = int.Parse(Console.ReadLine());

const int N2 = 2;

Console.WriteLine("resultado do dobro do valor é " + N1 * N2);



//2. Leiam o valor do lado de um quadrado; 

Console.WriteLine("Dê valor a um lado do quadrado");

Double L1 = double.Parse(Console.ReadLine());

int Mult = 4;



// 3. Calcular área e o perímetro; 



Double Perímetro = L1 * Mult;

Double Área = L1 * L1;



//  4. Exibir o resultado 



Console.WriteLine("O resultado do perímetro é  " + Perímetro);

Console.WriteLine("O resultado da área é  " + Área);



//  5. 5. Exibir se é um quadrado grande ou pequeno. 

//  Um quadrado grande tem sua área maior que 1000; 



if (Perímetro > 1000)

{

    Console.WriteLine("O quadrado é grande");

}

else

{

    Console.WriteLine("O quadrado é pequeno");


}

