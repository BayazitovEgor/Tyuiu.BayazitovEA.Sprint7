using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Tyuiu.BayazitovEA.Sprint7.Project.V4.Lib;

namespace Tyuiu.BayazitovEA.Sprint7.Project.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void Test1()
        {
            DataService ds = new DataService();


            var books = new List<DataService.Book>();


            books = ds.AddBook(books, "Автор", "Книга", 2024, 1000);
            Assert.AreEqual(1, books.Count);
        }

        [TestMethod]
        public void Test2()
        {
            DataService ds = new DataService();


            var books = new List<DataService.Book>
            {
                new DataService.Book { Author = "A", Title = "1", Year = 2000, Price = 100 },
                new DataService.Book { Author = "B", Title = "2", Year = 2001, Price = 200 },
                new DataService.Book { Author = "C", Title = "3", Year = 2002, Price = 300 }
            };

            var result = ds.SearchBooks(books, "A");
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void Test3()
        {
            DataService ds = new DataService();

            var books = new List<DataService.Book>
            {
                new DataService.Book { Author = "B", Title = "2", Year = 2001, Price = 200 },
                new DataService.Book { Author = "C", Title = "3", Year = 2002, Price = 300 },
                new DataService.Book { Author = "A", Title = "1", Year = 2000, Price = 100 }
            };


            var sorted = ds.SortByAuthor(books);
            Assert.AreEqual("A", sorted[0].Author);
        }

        [TestMethod]
        public void Test4()
        {
            DataService ds = new DataService();

            var books = new List<DataService.Book>
            {
                new DataService.Book { Author = "A", Title = "1", Year = 100, Price = 50 },
                new DataService.Book { Author = "B", Title = "2", Year = 300, Price = 150 },
                new DataService.Book { Author = "C", Title = "3", Year = 200, Price = 100 }
            };

            Assert.AreEqual(300, ds.TotalPrice(books)); 
            Assert.AreEqual(100, ds.AveragePrice(books));
            Assert.AreEqual("B", ds.MostExpensive(books).Author); 
        }
    }
}