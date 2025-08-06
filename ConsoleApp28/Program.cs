using System;
using System.Collections.Generic;
namespace ConsoleApp28
{
    //public delegate string BookFunctionDelegate(Book book);
    //
    //public class Book
    //{
    //    public string ISBN { get; set; }
    //    public string Title { get; set; }
    //    public string[] Authors { get; set; }
    //    public DateTime PublicationDate { get; set; }
    //    public decimal Price { get; set; }
    //
    //    public Book(string isbn, string title, string[] authors, DateTime publicationDate, decimal price)
    //    {
    //        ISBN = isbn;
    //        Title = title;
    //        Authors = authors;
    //        PublicationDate = publicationDate;
    //        Price = price;
    //    }
    //}
    //
    //public class BookFunctions
    //{
    //    public static string GetTitle(Book b)
    //    {
    //        return b.Title;
    //    }
    //
    //    public static string GetAuthors(Book b)
    //    {
    //        return string.Join(", ", b.Authors);
    //    }
    //
    //    public static string GetPrice(Book b)
    //    {
    //        return b.Price.ToString("C");
    //    }
    //}
    //
    //public class LibraryEngine
    //{
    //    public static void ProcessBooks(List<Book> bList, BookFunctionDelegate fPtr)
    //    {
    //        foreach (Book b in bList)
    //        {
    //            Console.WriteLine(fPtr(b));
    //        }
    //    }
    //
    //    public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
    //    {
    //        foreach (Book b in bList)
    //        {
    //            Console.WriteLine(fPtr(b));
    //        }
    //    }
    //
    //}
    internal class Program
    {
         
        static void Main(string[] args)
        {
            // List<Book> books = new List<Book>
            // {
            //    new Book("123-456-789", "C# Programming", new string[] { "John Doe", "Jane Smith" }, new DateTime(2020, 1, 15), 49.99m),
            //    new Book("987-654-321", "Advanced C#", new string[] { "Alice Johnson" }, new DateTime(2021, 5, 20), 59.99m)
            // };

            #region User Defined Delegate Datatype
            // Console.WriteLine("Case (a): User Defined Delegate Datatype");
            // LibraryEngine.ProcessBooks(books, new BookFunctionDelegate(BookFunctions.GetTitle));
            #endregion

            #region BCL Delegates
            // Console.WriteLine("\nCase (b): BCL Delegates");
            // LibraryEngine.ProcessBooks(books, (Func<Book, string>)BookFunctions.GetTitle);
            // #endregion
            #endregion
            #region Anonymous Method (GetISBN)
            //Console.WriteLine("\nCase (c): Anonymous Method (GetISBN)");
            //BookFunctionDelegate getISBN = delegate (Book b) { return b.ISBN; };
            //LibraryEngine.ProcessBooks(books, getISBN);
            #endregion

            #region  Lambda Expression (GetPublicationDate)
            //Console.WriteLine("\nCase (d): Lambda Expression (GetPublicationDate)");
            //Func<Book, string> getPublicationDate = b => b.PublicationDate.ToString("yyyy-MM-dd");
            //LibraryEngine.ProcessBooks(books, getPublicationDate);
            #endregion
        }
    }
}
