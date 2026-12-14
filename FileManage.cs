using System;
using System.IO;
namespace pr24
{
    public static class FileManager
    {
        private const string FilePath = "books.txt";
        public static void LoadBooks()
        {
            if (!File.Exists(FilePath))
                return;

            BookStorage.Books.Clear();
            using (var reader = new StreamReader(FilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    var parts = line.Split(';');
                    if (parts.Length == 3 && int.TryParse(parts[2], out int year))
                    {
                        BookStorage.AddBook(new Book
                        {
                            Title = parts[0],
                            Author = parts[1],
                            Year = year
                        });
                    }
                }
            }
        }
        public static void SaveBooks()
        {
            using (var writer = new StreamWriter(FilePath, false))
            {
                foreach (var book in BookStorage.Books)
                {
                    writer.WriteLine($"{book.Title};{book.Author};{book.Year}");
                }
            }
        }
    }
}