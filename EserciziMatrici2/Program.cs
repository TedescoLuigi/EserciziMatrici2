namespace EserciziMatrici2
{
    internal class Program
    {
        //Esercizio 1
        static bool VerificaMatrice(int[,] matrice, int n, int m)
        {
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i, j] < n || matrice[i, j] > m)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        //Esercizio 2

        static bool VerificaDiagonali(int[,] matrice)
        {
            int sommaDP = 0;
            int sommaDS = 0;
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                sommaDP += matrice[i, i];
                sommaDS += matrice[i, matrice.GetLength(1) - 1 - i];
            }
            return sommaDP == sommaDS;
        }

        //Esercizio 3 

        static bool VerificaBordi(int[,] matrice)
        {
            int valoreBordo = matrice[0, 0];
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                if (matrice[i, 0] != valoreBordo || matrice[i, matrice.GetLength(1) - 1] != valoreBordo)
                {
                    return false;
                }
            }
            for (int j = 0; j < matrice.GetLength(1); j++)
            {
                if (matrice[0, j] != valoreBordo || matrice[matrice.GetLength(0) - 1, j] != valoreBordo)
                {
                    return false;
                }
            }
            return true;
        }


        //esercizio 4 
        static void Main(string[] args)
        {
            //es 1
            Console.WriteLine("-----Esercizio 1-----");
            int[,] matrice = {
                { 1, 2, 3 },
                { 4, 4, 6 },
                { 7, 8, 9 }
            };
            int n = 1;
            int m = 9;
            bool risultato = VerificaMatrice(matrice, n, m);
            Console.WriteLine($"La matrice è valida: {risultato}");

            //es 2
            Console.WriteLine("-----Esercizio 2-----");
            int[,] matrice2 = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            bool risultato2 = VerificaDiagonali(matrice2);
            Console.WriteLine($"Le somme delle diagonali sono uguali: {risultato2}");

            //es 3
            Console.WriteLine("-----Esercizio 3-----");
            int[,] matrice3 = {
                { 1, 1, 1 },
                { 1, 2, 1 },
                { 1, 1, 1 }
            };
            bool risultato3 = VerificaBordi(matrice3);
            Console.WriteLine($"I bordi della matrice sono uguali: {risultato3}");





        }
    }
}
