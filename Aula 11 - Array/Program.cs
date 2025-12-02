int[] notas = new int[2];

Console.WriteLine("nota p1");
notas[0] = int.Parse(Console.ReadLine()!);

Console.WriteLine("nota p2");
notas[1] = int.Parse(Console.ReadLine()!);

Console.WriteLine("nota final" + ((notas[0] + notas[1]) / 2));


List<int> notas = new List<int>();

Console.WriteLine("notas p1");

notas.Add(int.Parse(Console.ReadLine()));

Console.WriteLine("notas p2");

notas.Add(int.Parse(Console.ReadLine()));

Console.WriteLine("nota final" + ((notas[0] + notas[1]) / 2));

for (int i = 0; i < notas.Count; i++)
{
    Console.WriteLine(notas[i]);
}

//-------------------------------------------------------

int[] notasArray = notas.ToArray();

//-------------------------------------------------------

Random random = new Random();

List<int> numeros = new ();

for (int i = 0; i < random.Next(1, 10001); i++)
{
    numeros.Add (random.Next(1, 101));
}

for (int i = 0;i < numeros.Count;i++)
{
    int numero = numeros[i];
    if (numero % 2 == 0)
    {
        Console.WriteLine(numero);
    }
}

