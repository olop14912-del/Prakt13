using System;
using System.IO; 
using System.Windows;

namespace Prakt13
{
    public partial class Options : Window
    {
        public Options()
        {
            InitializeComponent();
        }

        // При открытии окна подставляем текущие размеры из класса Data1
        private void Window_Activated(object sender, EventArgs e)
        {
            txtRows.Text = Data1.RowCount.ToString();
            txtCols.Text = Data1.ColCount.ToString();
            txtRows.Focus();
        }

        // Нажатие кнопки «Задать»
        private void BtnSet_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем количество строк
            if (!int.TryParse(txtRows.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Ошибка в количестве строк! Введите целое число больше 0.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                txtRows.Focus();
                return;
            }

            // Проверяем количество столбцов
            if (!int.TryParse(txtCols.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Ошибка в количестве столбцов! Введите целое число больше 0.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                txtCols.Focus();
                return;
            }

            // Передаём новые значения в общий класс Data1
            Data1.RowCount = rows;
            Data1.ColCount = cols;

            // Сохраняем настройки в файл конфигурации config.ini (с обработкой исключений)
            try
            {
                using (StreamWriter file = new StreamWriter("config.ini"))
                {
                    file.WriteLine(rows);
                    file.WriteLine(cols);
                }
            }
            catch
            {
                MessageBox.Show("Не удалось сохранить файл config.ini!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            DialogResult = true;
            Close();
        }

        // Нажатие кнопки «Отмена»
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}