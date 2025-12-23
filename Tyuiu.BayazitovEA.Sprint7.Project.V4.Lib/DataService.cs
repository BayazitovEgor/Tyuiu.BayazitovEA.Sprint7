using System;
using System.Collections.Generic;
using System.IO;

namespace Tyuiu.BayazitovEA.Sprint7.Project.V4.Lib
{
    public class DataService
    {
        public struct Book
        {
            public string Author;
            public string Title;
            public int Year;
            public decimal Price;
        }

        public List<Book> LoadBooks(string filePath)
        {
            List<Book> books = new List<Book>();

            if (!File.Exists(filePath)) return books;

            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                if (parts.Length >= 4)
                {
                    Book book = new Book();
                    book.Author = parts[0];
                    book.Title = parts[1];

                    if (int.TryParse(parts[2], out int year))
                        book.Year = year;

                    if (decimal.TryParse(parts[3], out decimal price))
                        book.Price = price;

                    books.Add(book);
                }
            }

            return books;
        }

        public void SaveBooks(string filePath, List<Book> books)
        {
            List<string> lines = new List<string>();
            lines.Add("Автор;Название;Год;Цена");

            foreach (Book book in books)
            {
                string line = $"{book.Author};{book.Title};{book.Year};{book.Price}";
                lines.Add(line);
            }

            File.WriteAllLines(filePath, lines);
        }

        public List<Book> SearchBooks(List<Book> books, string searchText)
        {
            List<Book> result = new List<Book>();

            if (string.IsNullOrEmpty(searchText)) return books;

            string search = searchText.ToLower();

            foreach (Book book in books)
            {
                if (book.Author.ToLower().Contains(search) ||
                    book.Title.ToLower().Contains(search))
                {
                    result.Add(book);
                }
            }

            return result;
        }

        public List<Book> SortByAuthor(List<Book> books)
        {
            List<Book> sorted = new List<Book>(books);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].Author.CompareTo(sorted[j + 1].Author) > 0)
                    {
                        Book temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }

        public List<Book> SortByYear(List<Book> books)
        {
            List<Book> sorted = new List<Book>(books);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].Year > sorted[j + 1].Year)
                    {
                        Book temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }

        public List<Book> AddBook(List<Book> books, string author, string title, int year, decimal price)
        {
            Book newBook = new Book
            {
                Author = author,
                Title = title,
                Year = year,
                Price = price
            };

            books.Add(newBook);
            return books;
        }

        public decimal TotalPrice(List<Book> books)
        {
            decimal total = 0;
            foreach (Book book in books)
                total += book.Price;
            return total;
        }

        public decimal AveragePrice(List<Book> books)
        {
            if (books.Count == 0) return 0;
            return TotalPrice(books) / books.Count;
        }

        public Book MostExpensive(List<Book> books)
        {
            if (books.Count == 0) return new Book();

            Book mostExpensive = books[0];
            foreach (Book book in books)
            {
                if (book.Price > mostExpensive.Price)
                    mostExpensive = book;
            }
            return mostExpensive;
        }
    }
}