using System;
using System.Data; 
using System.IO; 
namespace LibMas
{
    /// <summary>
    /// Библиотека для типовых операций с матрицами (заполнение, очистка, сохранение, чтение)
    /// </summary>
    public static class MatrixLib
    {
        /// <summary>
        /// Заполняет матрицу случайными целыми числами от min до max
        /// </summary>
        public static void Fill(int[,] mas, int min = 1, int max = 9)
        {
            Random rnd = new Random();
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    mas[i, j] = rnd.Next(min, max + 1);
                }
            }
        }

        /// <summary>
        /// Очищает матрицу (заполняет нулями)
        /// </summary>
        public static void Clear(int[,] mas)
        {
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    mas[i, j] = 0;
                }
            }
        }

        /// <summary>
        /// Сохраняет матрицу в текстовый файл
        /// </summary>
        public static void Save(int[,] mas, string path)
        {
            using (StreamWriter file = new StreamWriter(path))
            {
                // Первые две строки файла — размеры матрицы M и N
                file.WriteLine(mas.GetLength(0));
                file.WriteLine(mas.GetLength(1));

                // Затем записываем все элементы по порядку
                for (int i = 0; i < mas.GetLength(0); i++)
                {
                    for (int j = 0; j < mas.GetLength(1); j++)
                    {
                        file.WriteLine(mas[i, j]);
                    }
                }
            }
        }

        /// <summary>
        /// Читает матрицу из текстового файла
        /// </summary>
        public static int[,] Open(string path)
        {
            using (StreamReader file = new StreamReader(path))
            {
                // Читаем размеры матрицы
                int rows = Convert.ToInt32(file.ReadLine());
                int cols = Convert.ToInt32(file.ReadLine());

                int[,] mas = new int[rows, cols];

                // Читаем элементы
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        mas[i, j] = Convert.ToInt32(file.ReadLine());
                    }
                }
                return mas;
            }
        }

        /// <summary>
        /// Преобразует двумерный массив int[,] в таблицу DataTable для вывода в DataGrid
        /// </summary>
        public static DataTable ToDataTable(int[,] mas)
        {
            DataTable dt = new DataTable();

            // Создаём столбцы: Ст1, Ст2, Ст3...
            for (int j = 0; j < mas.GetLength(1); j++)
            {
                dt.Columns.Add("Ст" + (j + 1), typeof(int));
            }

            // Заполняем строки таблицы
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    row[j] = mas[i, j];
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}