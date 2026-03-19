namespace matrici5Somma1
{
    internal class Program
    {
        static void Stampa(int[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"[{m[i, j]}]");
                }

                Console.WriteLine();
            }

        }

        static int[,] Somma(int[,] m, int[,] m1)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {

                    for (int k = 0; k < m.GetLength(0); k++)
                    {
                        for (int l = 0; l < m.GetLength(1); l++)
                        {

                            if(k!=i && l != j)
                            {
                                m1[i, j] = m1[i, j] + m[k, l];
                            }

                        }
                    }

                }
            }

            return m1;
        }

        static void Main(string[] args)
        {
            int[,] m = { { 1, 2, 3 }, { 3, 4, 5 }, { 6, 7, 8 } };
            int[,] m1 = new int[m.GetLength(0), m.GetLength(1)];

            Stampa(m);

            Console.WriteLine();

            Stampa(Somma(m, m1));
        }
    }
}
