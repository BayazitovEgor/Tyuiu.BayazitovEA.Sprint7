using System;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class FormAddBook : Form
    {
        public FormAddBook()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            // Простая валидация при нажатии кнопки Добавить
            buttonAdd.Click += ButtonAdd_Click;

            // Закрытие по кнопке Отмена
            buttonCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            // Фокус на поле Автор при открытии
            this.Shown += (s, e) => textBoxAuthor.Focus();
        }

        private void ButtonAdd_Click(object? sender, EventArgs e)
        {
            // Простая проверка обязательных полей
            if (string.IsNullOrWhiteSpace(textBoxAuthor.Text))
            {
                MessageBox.Show("Введите автора книги");
                textBoxAuthor.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxBookTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                textBoxBookTitle.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Методы для получения данных
        public string GetAuthor()
        {
            return textBoxAuthor.Text.Trim();
        }

        public string GetTitle()
        {
            return textBoxBookTitle.Text.Trim();
        }

        public int GetYear()
        {
            if (int.TryParse(textBoxYear.Text, out int year))
                return year;
            return DateTime.Now.Year;
        }

        public decimal GetPrice()
        {
            if (decimal.TryParse(textBoxPrice.Text, out decimal price))
                return price;
            return 0;
        }
    }
}