using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_basics_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
                // Q1
                string title = "clean code";
                string upperTitle = title.ToUpper();
                Console.WriteLine(title);
                Console.WriteLine(upperTitle);

                // Q2
                string book1 = "Clean Code";
                string book2 = "Clean Code";
                Console.WriteLine(ReferenceEquals(book1, book2));

                // Q3
                StringBuilder sb = new StringBuilder();
                sb.Append("Book List");
                sb.Append(" - Updated");
                Console.WriteLine(sb);

                // Q4
                sb.Replace("Book List", "Library");
                Console.WriteLine(sb);

                // Q5
                string bookTitle = "Clean Code";
                int pages = 464;
                string result1 = "Book: " + bookTitle + ", Pages: " + pages;
                Console.WriteLine(result1);

                // Q6
                string result2 = $"Book: {bookTitle}, Pages: {pages}";
                Console.WriteLine(result2);

                // Q7
                string result3 = string.Format("Book: {0}, Pages: {1}", bookTitle, pages);
                Console.WriteLine(result3);

                // Q8
                int bookPages = 464;
                if (bookPages > 300)
                {
                    Console.WriteLine("Long Book");
                }
                else
                {
                    Console.WriteLine("Short Book");
                }

                // Q9
                int pagesCount = 464;
                bool isAvailable = true;
                if (pagesCount > 300 && isAvailable == true)
                {
                    Console.WriteLine("You can borrow this book");
                }

                // Q10
                string selectedTitle = "Refactoring";
                switch (selectedTitle)
                {
                    case "Clean Code":
                        Console.WriteLine("Great choice!");
                        break;

                    case "Refactoring":
                        Console.WriteLine("Nice pick!");
                        break;

                    default:
                        Console.WriteLine("Never heard of it");
                        break;
                }

                // Q11
                int totalPages = 464;
                string sizeLabel = totalPages > 300 ? "Long Book" : "Short Book";
                Console.WriteLine(sizeLabel);

                // Q12
                string[] books = {"Clean Code","The Pragmatic Programer","Refactoring"};
                for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i]}");
                }

                // Q13
                int x = 0;
                while (x < books.Length)
                {
                    Console.WriteLine(books[x]);
                    x++;
                }

                // Q14
                int counter = 0;
                do
                {
                    Console.WriteLine("Checking book...");
                    counter++;
                } while (counter < 3);

                // Q15
                foreach (string book in books)
                {
                    Console.WriteLine(book);
                }

                // Q16
                foreach (string book in books)
                {
                    if (book == "Refactoring")
                    {
                        break;
                    }
                    Console.WriteLine(book);
                }

                // Q17
                foreach (string book in books)
                {
                    if (book == "The Pragmatic Programmer")
                    {
                        continue;
                    }
                    Console.WriteLine(book);
                }

                // Q18
                PrintFirstBook(books);
            }

        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }
        
    }
}
