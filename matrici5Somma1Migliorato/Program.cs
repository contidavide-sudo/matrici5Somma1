namespace matrici5Somma1
{
    internal class Program
    {
        static void Stampa(int[,] m, int[] arrayColonne, int[] arrayRighe)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"[{m[i, j]}]");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            Console.Write("Array Colonne: ");
            for (int i=0; i < arrayColonne.Length; i++)
            { 
                Console.Write($"[{arrayColonne[i]}] ");
            }

            Console.WriteLine();

            Console.Write("Array Righe: ");
            for (int i = 0; i < arrayRighe.Length; i++)
            {               
                Console.Write($" [{arrayRighe[i]}] ");
            }

        }

        static int Somma(int[,] m)
        {
            int sommaTot = 0;

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    sommaTot=sommaTot + m[i,j];

                }
            }

            return sommaTot;
            
        }

        static int[] GeneraVrighe(int[,] m)
        {
            int[] arrayRighe = new int[m.GetLength(0)];

            for(int i=0; i<m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    arrayRighe[i]=arrayRighe[i] + m[i,j];

                }
            }

            return arrayRighe;  
        }

        static int[] GeneraVcolonne(int[,] m)
        {
            int[] arrayColonne = new int[m.GetLength(1)];

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    arrayColonne[j] = arrayColonne[j] + m[i, j];

                }
            }

            return arrayColonne;
        }

        static void Main(string[] args)
        {
            int[,] m = { { 1, 2, 3 }, { 3, 4, 5 }, { 6, 7, 8 } };
            int[,] m1 = new int[m.GetLength(0), m.GetLength(1)];      

            int somma=Somma(m);

            int[] arrayC=GeneraVcolonne(m);
            int[] arrayR = GeneraVrighe(m);

            Stampa(m, arrayC, arrayR);

            Console.WriteLine();

            for (int i = 0; i < m1.GetLength(0); i++)
            {
                for (int j = 0; j < m1.GetLength(1); j++)
                {
                    m1[i, j] = somma - arrayC[j] - arrayR[i] + m[i, j];
                }
            }

            for (int i = 0; i < m1.GetLength(0); i++)
            {
                for (int j = 0; j < m1.GetLength(1); j++)
                {
                    Console.Write($"[{m1[i, j]}]");
                }

                Console.WriteLine();
            }


        }
    }
}

