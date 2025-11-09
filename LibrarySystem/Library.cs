using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Library
    {
        private List<Book> books;
        private readonly string filePath = "libraryData.json";
        public Library()
        {
            books = new List<Book>();
            LoadData();
        }
        public void AddBook(string title, string author)
        {
            int id = books.Count + 1;
            books.Add(new Book(id, title, author));
            Console.WriteLine($"\n Book '{title}' added successfully!");
            SaveData();
        }
        public void DisplayBooks(bool onlyAvailable = false)
        {
            Console.WriteLine();
            var list = onlyAvailable ? books.Where(b => !b.IsBorrowed).ToList() : books;

            if (list.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }
            Console.WriteLine(onlyAvailable ? " Available Books:" : " All Books:");
            foreach (var b in list)
                Console.WriteLine(b);
        }
        public void BorrowBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("\n Book not found.");
                return;
            }

            if (book.IsBorrowed)
                Console.WriteLine($"\n Book '{book.Title}' is already borrowed.");
            else
            {
                book.IsBorrowed = true;
                Console.WriteLine($"\n You borrowed '{book.Title}'.");
                SaveData();
            }
        }
        public void ReturnBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("\n Book not found.");
                return;
            }

            if (!book.IsBorrowed)
                Console.WriteLine($"\n Book '{book.Title}' was not borrowed.");
            else
            {
                book.IsBorrowed = false;
                Console.WriteLine($"\n Book '{book.Title}' returned successfully.");
                SaveData();
            }
        }
        private void SaveData()
        {
            string json = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        private void LoadData()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
            }
        }
    }
}