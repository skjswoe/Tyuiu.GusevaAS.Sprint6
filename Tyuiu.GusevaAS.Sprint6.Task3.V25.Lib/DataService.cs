using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GusevaAS.Sprint6.Task3.V25.Lib
{
    public class DataService : ISprint6Task3V25
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int[] colArray = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                colArray[i] = matrix[i, 2];
            }

            Array.Sort(colArray);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 2] = colArray[i];
            }

            return matrix;
        }
    }
}
