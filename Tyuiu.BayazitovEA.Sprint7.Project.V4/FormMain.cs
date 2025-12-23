using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.BayazitovEA.Sprint7.Project.V4;
using Tyuiu.BayazitovEA.Sprint7.Project.V4.Lib;

namespace LibraryApp
{
    public partial class FormMain : Form
    {
        private List<DataService.Book> books = new List<DataService.Book>();
        private DataService ds = new DataService();
        private string filePath;

        public FormMain()
        {
            InitializeComponent();
            openFileDialogLoad_BEA.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialogSave_BEA.Filter = "CSV файлы (*.csv)|*.csv";

            chartYear_BEA.Series.Clear();
            chartYear_BEA.ChartAreas.Add(new ChartArea());

            Series series = new Series();
            series.ChartType = SeriesChartType.Line;
            series.Color = Color.Blue;
            chartYear_BEA.Series.Add(series);
        }

        private void buttonLoad_BEA_Click(object sender, EventArgs e)
        {
            if (openFileDialogLoad_BEA.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialogLoad_BEA.FileName;
                books = ds.LoadBooks(filePath);

                dataGridViewBooks_BEA.Rows.Clear();
                dataGridViewBooks_BEA.Columns.Clear();

                dataGridViewBooks_BEA.Columns.Add("Author", "Автор");
                dataGridViewBooks_BEA.Columns.Add("Title", "Название");
                dataGridViewBooks_BEA.Columns.Add("Year", "Год");
                dataGridViewBooks_BEA.Columns.Add("Price", "Цена");
                dataGridViewBooks_BEA.Columns["Price"].DefaultCellStyle.Format = "C2";

                foreach (var book in books)
                {
                    dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
                }

                labelCount_BEA.Text = $"Книг: {books.Count}";
            }
        }

        private void buttonSave_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0) return;

            if (saveFileDialogSave_BEA.ShowDialog() == DialogResult.OK)
            {
                ds.SaveBooks(saveFileDialogSave_BEA.FileName, books);
                MessageBox.Show($"Сохранено {books.Count} книг", "Сохранение");
            }
        }

        private void buttonAdd_BEA_Click(object sender, EventArgs e)
        {
            string author = Microsoft.VisualBasic.Interaction.InputBox("Введите автора:", "Добавить книгу");
            if (string.IsNullOrEmpty(author)) return;

            string title = Microsoft.VisualBasic.Interaction.InputBox("Введите название:", "Добавить книгу");
            if (string.IsNullOrEmpty(title)) return;

            string yearText = Microsoft.VisualBasic.Interaction.InputBox("Введите год:", "Добавить книгу");
            if (!int.TryParse(yearText, out int year)) year = DateTime.Now.Year;

            string priceText = Microsoft.VisualBasic.Interaction.InputBox("Введите цену:", "Добавить книгу");
            if (!decimal.TryParse(priceText, out decimal price)) price = 0;

            DataService.Book newBook = new DataService.Book
            {
                Author = author,
                Title = title,
                Year = year,
                Price = price
            };

            books.Add(newBook);
            dataGridViewBooks_BEA.Rows.Add(author, title, year, price);
            labelCount_BEA.Text = $"Книг: {books.Count}";
        }

        private void buttonSearch_BEA_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearch_BEA.Text.ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                dataGridViewBooks_BEA.Rows.Clear();
                foreach (var book in books)
                {
                    dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
                }
                return;
            }

            dataGridViewBooks_BEA.Rows.Clear();
            int found = 0;

            foreach (var book in books)
            {
                if (book.Author.ToLower().Contains(searchText) ||
                    book.Title.ToLower().Contains(searchText))
                {
                    dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
                    found++;
                }
            }

            labelCount_BEA.Text = $"Найдено: {found}";
        }
        //СОРТИРОВКИ
        private void buttonSortAuthor_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0) return;

            for (int i = 0; i < books.Count - 1; i++)
            {
                for (int j = 0; j < books.Count - i - 1; j++)
                {
                    if (string.Compare(books[j].Author, books[j + 1].Author) > 0)
                    {
                        var temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }

            dataGridViewBooks_BEA.Rows.Clear();
            foreach (var book in books)
            {
                dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
            }
        }

        private void buttonSortYear_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0) return;

            for (int i = 0; i < books.Count - 1; i++)
            {
                for (int j = 0; j < books.Count - i - 1; j++)
                {
                    if (books[j].Year > books[j + 1].Year)
                    {
                        var temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }

            dataGridViewBooks_BEA.Rows.Clear();
            foreach (var book in books)
            {
                dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
            }
        }

        private void buttonSortPrice_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0) return;

            for (int i = 0; i < books.Count - 1; i++)
            {
                for (int j = 0; j < books.Count - i - 1; j++)
                {
                    if (books[j].Price > books[j + 1].Price)
                    {
                        var temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }

            dataGridViewBooks_BEA.Rows.Clear();
            foreach (var book in books)
            {
                dataGridViewBooks_BEA.Rows.Add(book.Author, book.Title, book.Year, book.Price);
            }
        }
        //ГРАФИК
        private void buttonCharts_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0)
            {
                MessageBox.Show("Нет данных для графиков");
                return;
            }


            chartYear_BEA.Series[0].Points.Clear();


            for (int i = 0; i < books.Count; i++)
            {
                try
                {
                    int year = books[i].Year;
                    chartYear_BEA.Series[0].Points.AddXY(i + 1, year);
                }
                catch
                {
                    continue;
                }
            }
        }

        private void buttonStats_BEA_Click(object sender, EventArgs e)
        {
            if (books.Count == 0)
            {
                MessageBox.Show("Нет книг");
                return;
            }

            decimal total = 0;
            int minYear = int.MaxValue;
            int maxYear = int.MinValue;

            foreach (var book in books)
            {
                total += book.Price;
                if (book.Year < minYear) minYear = book.Year;
                if (book.Year > maxYear) maxYear = book.Year;
            }

            decimal avg = total / books.Count;

            MessageBox.Show(
                $"Всего книг: {books.Count}\n" +
                $"Общая стоимость: {total:C}\n" +
                $"Средняя цена: {avg:C}\n" +
                $"Годы: {minYear} - {maxYear}",
                "Статистика");
        }

        private void buttonClear_BEA_Click(object sender, EventArgs e)
        {
            books.Clear();
            dataGridViewBooks_BEA.Rows.Clear();
            textBoxSearch_BEA.Text = "";
            chartYear_BEA.Series[0].Points.Clear();
            labelCount_BEA.Text = "Книг: 0";
        }

        private void buttonHelp_BEA_Click(object sender, EventArgs e)
        {

            FormInstructions formInstructions = new FormInstructions();
            formInstructions.ShowDialog();
            formInstructions.Dispose();
        }

    }
}