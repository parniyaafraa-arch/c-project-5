namespace c__project_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] A = new int [2, 2];
            int[,] B = new int [ 2, 2];
			int[,] Sum = new int[2, 2];
			int[,] Mul = new int[2, 2];

            Console.WriteLine("enter values for matrix A");
            for (int i=0;i<2;i++)
            {
                for (int j=0;j<2;j++)
                {
                    Console.WriteLine($"A[{i},{j}]");

                    A[i, j] = int.Parse(Console.ReadLine());
				}   
            }
            Console.WriteLine("enter values for matrix B");
			for (int i = 0; i < 2; i++)
            {
				for (int j = 0; j < 2; j++)
				{
					Console.WriteLine($"B[{i},{j}]");

					B[i, j] = int.Parse(Console.ReadLine());
				}
			}

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {

                    Sum[i, j] = A[i,j] + B[i,j];

                }    
            }
			for (int i = 0; i < 2; i++)
            {
				for (int j = 0; j < 2; j++)
                {
                    Mul[i, j] = 0;
                    for (int k=0;k<2;k++)
                    {
                        Mul[i, j] += A[i, k] * B[k, j];

                    }
                }
			}
			Console.WriteLine("nmatrix A+B:");
            PrintMatrix(Sum);

			Console.WriteLine("nmatrix A+B:");
			PrintMatrix(Mul);
		}
		static void PrintMatrix(int[,] matrix)
        {
            for (int i=0; i<matrix.GetLength(1);i++)
            {
                for (int j = 0; i < matrix.GetLength(1); j++)
                {

                    Console.WriteLine(matrix[i,j]+"\t");

				}
				Console.WriteLine();





			}










        }
	}

}
