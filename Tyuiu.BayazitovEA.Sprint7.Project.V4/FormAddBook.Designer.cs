using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    partial class FormAddBook
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Создаем компоненты
            labelAuthor = new Label();
            textBoxAuthor = new TextBox();

            labelBookTitle = new Label();
            textBoxBookTitle = new TextBox();

            labelYear = new Label();
            textBoxYear = new TextBox();

            labelPrice = new Label();
            textBoxPrice = new TextBox();

            buttonAdd = new Button();
            buttonCancel = new Button();

            // Настройка формы
            this.Text = "Добавить книгу";
            this.Size = new Size(350, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Автор
            labelAuthor.Text = "Автор:";
            labelAuthor.Location = new Point(20, 20);
            labelAuthor.Size = new Size(80, 20);

            textBoxAuthor.Location = new Point(110, 20);
            textBoxAuthor.Size = new Size(200, 20);

            // Название книги
            labelBookTitle.Text = "Название:";
            labelBookTitle.Location = new Point(20, 50);
            labelBookTitle.Size = new Size(80, 20);

            textBoxBookTitle.Location = new Point(110, 50);
            textBoxBookTitle.Size = new Size(200, 20);

            // Год
            labelYear.Text = "Год:";
            labelYear.Location = new Point(20, 80);
            labelYear.Size = new Size(80, 20);

            textBoxYear.Location = new Point(110, 80);
            textBoxYear.Size = new Size(100, 20);
            textBoxYear.Text = DateTime.Now.Year.ToString();

            // Цена
            labelPrice.Text = "Цена:";
            labelPrice.Location = new Point(20, 110);
            labelPrice.Size = new Size(80, 20);

            textBoxPrice.Location = new Point(110, 110);
            textBoxPrice.Size = new Size(100, 20);
            textBoxPrice.Text = "0";

            // Кнопка Добавить
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(80, 150);
            buttonAdd.Size = new Size(90, 30);

            // Кнопка Отмена
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(180, 150);
            buttonCancel.Size = new Size(90, 30);

            // Добавляем все элементы на форму
            this.Controls.Add(labelAuthor);
            this.Controls.Add(textBoxAuthor);
            this.Controls.Add(labelBookTitle);
            this.Controls.Add(textBoxBookTitle);
            this.Controls.Add(labelYear);
            this.Controls.Add(textBoxYear);
            this.Controls.Add(labelPrice);
            this.Controls.Add(textBoxPrice);
            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonCancel);
        }

        // Объявление компонентов
        private Label labelAuthor;
        private TextBox textBoxAuthor;
        private Label labelBookTitle;
        private TextBox textBoxBookTitle;
        private Label labelYear;
        private TextBox textBoxYear;
        private Label labelPrice;
        private TextBox textBoxPrice;
        private Button buttonAdd;
        private Button buttonCancel;
    }
}