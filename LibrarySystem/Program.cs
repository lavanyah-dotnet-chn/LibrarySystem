using LibrarySystem;
using System;

namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            while (true)
            {
                Console.WriteLine("\n========== Library Menu ==========");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Display All Books");
                Console.WriteLine("3. Display Available Books");
                Console.WriteLine("4. Borrow Book");
                Console.WriteLine("5. Return Book");
                Console.WriteLine("6. Exit");
                Console.WriteLine("===================================");
                Console.Write("Enter your choice (1-6): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter book title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter book author: ");
                        string author = Console.ReadLine();
                        library.AddBook(title, author);
                        break;

                    case "2":
                        library.DisplayBooks();
                        break;

                    case "3":
                        library.DisplayBooks(true);
                        break;

                    case "4":
                        Console.Write("Enter book ID to borrow: ");
                        if (int.TryParse(Console.ReadLine(), out int borrowId))
                            library.BorrowBook(borrowId);
                        else
                            Console.WriteLine(" Invalid input.");
                        break;

                    case "5":
                        Console.Write("Enter book ID to return: ");
                        if (int.TryParse(Console.ReadLine(), out int returnId))
                            library.ReturnBook(returnId);
                        else
                            Console.WriteLine(" Invalid input.");
                        break;

                    case "6":
                        Console.WriteLine("\n Exiting... Data saved.");
                        return;

                    default:
                        Console.WriteLine("\n Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}