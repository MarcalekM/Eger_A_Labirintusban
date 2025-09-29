namespace Labirintus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorSize = 100;
            Console.ForegroundColor = ConsoleColor.White;

            int[,] matrix = new int[7, 15];
            for (int m_magassag = 0; m_magassag < matrix.GetLength(0); m_magassag++)
            {
                for (int m_szelesseg = 0; m_szelesseg < matrix.GetLength(1); m_szelesseg++)
                {
                    matrix[m_magassag, m_szelesseg] = 0;
                }
            }

            var egér = new Mouse(0, 0, matrix.GetLength(0)-1, matrix.GetLength(1)-1);
            
            matrix[0, 0] = 1;
            matrix[1, 0] = 1;
            matrix[2, 0] = 1;
            matrix[3, 0] = 1;
            matrix[4, 0] = 1;
            matrix[2, 1] = 1;
            matrix[4, 1] = 1;
            matrix[2, 2] = 1;
            matrix[4, 2] = 1;
            matrix[4, 3] = 1;
            matrix[4, 4] = 1;
            matrix[4, 5] = 1;
            matrix[4, 6] = 1;
            matrix[5, 4] = 1;
            matrix[6, 4] = 1;
            matrix[3, 4] = 1;
            matrix[2, 4] = 1;
            matrix[1, 4] = 1;
            matrix[1, 5] = 1;
            matrix[1, 6] = 1;
            matrix[1, 7] = 1;
            matrix[1, 8] = 1;
            matrix[2, 8] = 1;
            matrix[2, 9] = 1;
            matrix[3, 9] = 1;
            matrix[3, 10] = 1;
            matrix[3, 11] = 1;
            matrix[3, 12] = 1;
            matrix[3, 13] = 1;
            matrix[3, 14] = 1;
            matrix[4, 14] = 1;
            matrix[5, 14] = 1;
            matrix[6, 14] = 1;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j]);
                }
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.Red;
            int l = 0;
            while (!egér.Vege && egér.Memória.Where(m => m == egér.Memória.Last()).Count() < 5)
            {
                Console.SetCursorPosition(0, 15 + l);
                Console.Write(egér.Memória.Last() + " - " + $"{l}. lépés" + $" - {egér.UtolsoLepes}");
                egér.EmléketHozzáad();
                egér.Mozgas(matrix);
                l++;
                System.Threading.Thread.Sleep(800);
            }

            if (egér.Memória.Where(m => m == egér.Memória.Last()).Count() < 6) Console.WriteLine("\n\nA játéknak vége"); ;


            Console.ReadLine();
        }
    }
}
