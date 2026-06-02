
/*int[,] mat = new int[2, 3];

Random random = new Random();
for (int i = 0; i < mat.GetLength(0); i++)
{
    for (int c = 0; c < mat.GetLength(1); c++)
    {
        mat[i, c] = random.Next(1,10);

    }
}

for (int i = 0; i < mat.GetLength(0); i++)
{
    for (int c = 0; c < mat.GetLength(1); c++)
    {
        Console.Write(mat[i, c] + ", ");

    }
    Console.WriteLine();
}
*/
using ConsoleApp2;

Grafo g = new Grafo(4);
g.Agregar(0, 2);
g.Agregar(1, 3);
g.Agregar(2, 3);
g.Agregar(0, 1);
g.mostrar();

