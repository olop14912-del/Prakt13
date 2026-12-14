namespace Prakt13
{
    /// <summary>
    /// Вычислительный модуль для практической работы №13 (Вариант 12)
    /// </summary>
    public static class Calc
    {
        /// <summary>
        /// Находит сумму элементов K-го столбца матрицы (нумерация столбцов с 1)
        /// </summary>
        public static int GetColumnSum(int[,] mas, int k)
        {
            int sum = 0;
            int colIndex = k - 1; // Переводим номер столбца (с 1) в индекс массива (с 0)

            // Проходим по всем строкам выбранного столбца
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                sum += mas[i, colIndex];
            }

            return sum;
        }

        /// <summary>
        /// Находит произведение элементов K-го столбца матрицы (нумерация столбцов с 1)
        /// </summary>
        public static int GetColumnProduct(int[,] mas, int k)
        {
            int prod = 1;
            int colIndex = k - 1; // Переводим номер столбца (с 1) в индекс массива (с 0)

            // Проходим по всем строкам выбранного столбца
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                prod *= mas[i, colIndex];
            }

            return prod;
        }
    }
}