namespace ProductMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is a simple console app for matrix product calculation.\n");

            Console.WriteLine("\t--For first matrix--\n");
            Console.Write("Enter a number of rows: ");
            int row1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter a number of column: ");
            int column1 = Convert.ToInt32(Console.ReadLine());

            int[,] firstMatrix = new int[row1, column1];

            for (int i = 0; i < row1; i++)
            {
                for (int j = 0; j < column1; j++)
                {
                    Console.Write($"Enter a value ({i},{j}): ");
                    int x = Convert.ToInt32(Console.ReadLine());
                    firstMatrix[i, j] = x;
                }
            }

            Console.WriteLine("\t--For second matrix--");
            Console.Write("Enter a number of rows: ");
            int row2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter a number of column: ");
            int column2 = Convert.ToInt32(Console.ReadLine());

            int[,] secondMatrix = new int[row2, column2];

            for (int i = 0; i < row2; i++)
            {
                for (int j = 0; j < column2; j++)
                {
                    Console.Write($"Enter a value ({i},{j}): ");
                    int x = Convert.ToInt32(Console.ReadLine());
                    secondMatrix[i, j] = x;
                }
            }

            int[,] resultantMatrix = new int[row1,column2];

            for (int i = 0; i < row1; i++)
            {
                for(int j = 0;j < column2; j++)
                {
                    resultantMatrix[i, j] = 0;
                    for( int k = 0; k < row2; k++)
                    {
                        resultantMatrix[i, j] += firstMatrix[i, k] * secondMatrix[k, j];
                    }
                }
            }

            Console.WriteLine("The product matrix is: ");
            for (int i = 0; i < row1; i++)
            {
                for (int j = 0; j < column2; j++)
                {
                    Console.Write($"{resultantMatrix[i,j]}\t");
                }
                Console.WriteLine();
            }
        }
    }
}
