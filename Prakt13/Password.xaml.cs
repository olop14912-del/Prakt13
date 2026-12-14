using System;
using System.Windows;

namespace Prakt13
{
    public partial class Password : Window
    {
        public Password()
        {
            InitializeComponent();
        }

        // При открытии окна сразу ставим курсор в поле пароля
        private void Window_Activated(object sender, EventArgs e)
        {
            txtPas.Focus();
        }

        // Нажатие кнопки «Войти»
        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (txtPas.Password == "123")
            {
                // Пароль верный — возвращаем true и закрываем окно пароля
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Пароль неверен! Повторите ввод.", "Ошибка авторизации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtPas.Clear();
                txtPas.Focus();
            }
        }

        // Нажатие кнопки «Отмена»
        private void BtnEsc_Click(object sender, RoutedEventArgs e)
        {
            // Возвращаем false — главное окно поймёт, что вход отменён, и закроется
            DialogResult = false;
            Close();
        }
    }
}