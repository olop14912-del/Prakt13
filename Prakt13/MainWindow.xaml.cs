using System;
using System.ComponentModel; // Нужен для CancelEventArgs (событие Closing)
using System.Data;           // Нужен для DataRowView при редактировании DataGrid
using System.IO;             // Нужен для чтения файла config.ini
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;       // Диалоги Открыть / Сохранить файл
using LibMas;                // Наша библиотека для работы с матрицами

namespace Prakt13
{
    public partial class MainWindow : Window
    {
        // Двумерный массив (матрица)
        int[,] mas;

        // Старое значение ячейки (для отката при ошибочном вводе)
        string oldCellValue;

        // Флаг успешного входа по паролю (чтобы при «Отмена» не спрашивать про выход)
        bool isAuthorized = false;

        public MainWindow()
        {
            InitializeComponent();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 1. Открываем модальное окно ввода пароля
            Password pas = new Password();
            pas.Owner = this; // Указываем родительское окно

            if (pas.ShowDialog() == true)
            {
                isAuthorized = true;

                // 2. После успешного входа загружаем размер таблицы из config.ini
                LoadConfig();
            }
            else
            {
                Close();
            }
        }

        // Чтение размера таблицы из файла config.ini с использованием исключений
        private void LoadConfig()
        {
            try
            {
                using (StreamReader file = new StreamReader("config.ini"))
                {
                    int m = Convert.ToInt32(file.ReadLine());
                    int n = Convert.ToInt32(file.ReadLine());

                    if (m > 0 && n > 0)
                    {
                        tbRows.Text = m.ToString();
                        tbCols.Text = n.ToString();

                        // Создаём и заполняем таблицу согласно файлу конфигурации
                        mas = new int[m, n];
                        MatrixLib.Fill(mas, 1, 9);
                        ShowMatrix();
                    }
                }
            }
            catch
            {
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            // Если пользователь не прошёл авторизацию  закрываем сразу без вопроса
            if (!isAuthorized) return;

            MessageBoxResult result = MessageBox.Show(
                "Вы желаете завершить работу с программой?",
                "Выход из программы",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            // Если нажал Нет, то отменяем закрытие окна
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void BtnOptions_Click(object sender, RoutedEventArgs e)
        {
            // Передаём текущие размеры в статический класс Data1
            if (int.TryParse(tbRows.Text, out int m) && m > 0) Data1.RowCount = m;
            if (int.TryParse(tbCols.Text, out int n) && n > 0) Data1.ColCount = n;

            // Открываем модальное окно настроек
            Options opt = new Options();
            opt.Owner = this;

            // Если пользователь нажал Задать, применяем новые размеры к таблице
            if (opt.ShowDialog() == true)
            {
                tbRows.Text = Data1.RowCount.ToString();
                tbCols.Text = Data1.ColCount.ToString();

                mas = new int[Data1.RowCount, Data1.ColCount];
                MatrixLib.Fill(mas, 1, 9);
                ShowMatrix();
                ClearResult();
            }
        }

        private void ShowMatrix()
        {
            if (mas != null)
            {
                dataGrid.ItemsSource = MatrixLib.ToDataTable(mas).DefaultView;
                tbSize.Text = $"Размер таблицы: {mas.GetLength(0)} × {mas.GetLength(1)}";
                tbCell.Text = "Ячейка: не выбрана";
            }
            else
            {
                dataGrid.ItemsSource = null;
                tbSize.Text = "Размер таблицы: не задана";
                tbCell.Text = "Ячейка: не выбрана";
            }
        }

        private void ClearResult()
        {
            if (tbSum != null) tbSum.Clear();
            if (tbProd != null) tbProd.Clear();
        }

        private void BtnFill_Click(object sender, RoutedEventArgs e)
        {
            bool okM = int.TryParse(tbRows.Text, out int m);
            bool okN = int.TryParse(tbCols.Text, out int n);

            if (!okM || !okN || m <= 0 || n <= 0)
            {
                MessageBox.Show("Введите корректные положительные размеры матрицы M и N!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            mas = new int[m, n];
            MatrixLib.Fill(mas, 1, 9);

            ShowMatrix();
            ClearResult();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            mas = null;
            ShowMatrix();
            ClearResult();
        }

        private void BtnCalc_Click(object sender, RoutedEventArgs e)
        {
            if (mas == null)
            {
                MessageBox.Show("Матрица не создана! Сначала заполните её или задайте размер в Настройках.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int n = mas.GetLength(1);

            if (!int.TryParse(tbK.Text, out int k))
            {
                MessageBox.Show("Введите целое число K!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                tbK.Focus();
                return;
            }

            // По условию варианта 12 строго: 1 < K < N
            if (k <= 1 || k >= n)
            {
                MessageBox.Show($"Число K должно удовлетворять условию 1 < K < N!\n" +
                                $"Сейчас N = {n}. (Нужно N >= 3 и K от 2 до {n - 1}).",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                tbK.Focus();
                return;
            }

            int sum = Calc.GetColumnSum(mas, k);
            int prod = Calc.GetColumnProduct(mas, k);

            tbSum.Text = sum.ToString();
            tbProd.Text = prod.ToString();
        }

        private void TbK_TextChanged(object sender, TextChangedEventArgs e)
        {
            ClearResult();
        }

        private void DataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            int indexRow = e.Row.GetIndex();
            DataRowView row = (DataRowView)dataGrid.Items[indexRow];
            oldCellValue = row[indexColumn].ToString();
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            int indexRow = e.Row.GetIndex();
            TextBox tb = (TextBox)e.EditingElement;

            if (int.TryParse(tb.Text, out int value))
            {
                mas[indexRow, indexColumn] = value;
                ClearResult();
            }
            else
            {
                MessageBox.Show("В ячейку можно вводить только целые числа!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tb.Text = oldCellValue;
            }
        }

        private void DataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (dataGrid.CurrentCell.Column == null || dataGrid.CurrentCell.Item == null)
                return;

            int row = dataGrid.Items.IndexOf(dataGrid.CurrentCell.Item) + 1;
            int col = dataGrid.CurrentCell.Column.DisplayIndex + 1;
            tbCell.Text = $"Ячейка: [строка {row}, столбец {col}]";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (mas == null)
            {
                MessageBox.Show("Нет данных для сохранения!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.DefaultExt = ".txt";
            save.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (save.ShowDialog() == true)
            {
                try
                {
                    MatrixLib.Save(mas, save.FileName);
                    MessageBox.Show("Матрица успешно сохранена!", "Сохранение",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch
                {
                    MessageBox.Show("Ошибка при сохранении файла!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.DefaultExt = ".txt";
            open.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (open.ShowDialog() == true)
            {
                try
                {
                    mas = MatrixLib.Open(open.FileName);
                    tbRows.Text = mas.GetLength(0).ToString();
                    tbCols.Text = mas.GetLength(1).ToString();
                    ShowMatrix();
                    ClearResult();
                }
                catch
                {
                    MessageBox.Show("Не удалось прочитать матрицу! Проверьте файл.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CopyResult_Click(object sender, RoutedEventArgs e)
        {
            if (tbSum.Text != "" || tbProd.Text != "")
                Clipboard.SetText($"Сумма: {tbSum.Text}, Произведение: {tbProd.Text}");
        }

        private void ClearResult_Click(object sender, RoutedEventArgs e)
        {
            ClearResult();
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №14 (Многооконное приложение)\n" +
                "Вариант 12\n\n" +
                "Задача: Дана матрица M × N и число K (1 < K < N).\n" +
                "Найти сумму и произведение элементов K-го столбца.\n\n" +
                "Разработчик: [Твоя Фамилия И.О., Группа]",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Close(); // Вызовет событие Window_Closing с подтверждением
        }
    }
}