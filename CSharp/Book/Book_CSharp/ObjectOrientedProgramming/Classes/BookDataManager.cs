using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ObjectOrientedProgramming
{
    public class BookDataManager
    {
        private readonly string directoryPath;
        private readonly string fileName;
        private string FullFilePath => Path.Combine(directoryPath, fileName);

        public BookDataManager(string directoryPath = @"C:\\Users\\anam.fatima\\Desktop\\Speridian Internship\\C#\\Book\\Book_C#\\data\\", string fileName = "booksOOP.txt")
        {
            this.directoryPath = directoryPath;
            this.fileName = fileName;
            EnsureDirectoryExists();
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Directory created at: {directoryPath}");
                Console.ResetColor();
            }
        }

        public void SaveBooks(List<Book> books)
        {
            StringBuilder sb = new StringBuilder();

            foreach (Book book in books)
            {
                sb.Append($"Type:{book.GetType().Name};");
                sb.Append($"Id:{book.Id};Title:{book.Title};Author:{book.Author};Pages:{book.Pages};Price:{book.Price.ItemPrice};Currency:{book.Price.Currency};Published:{book.PublishDate:yyyy-MM-dd};Genre:{book.Genre};Available:{book.IsAvailable}");

                if (book is Textbook tb)
                    sb.Append($";Subject:{tb.Subject};EducationalLevel:{tb.EducationalLevel}");
                else if (book is EBook eb)
                    sb.Append($";FileSizeMB:{eb.FileSizeMB};ReaderDevice:{eb.ReaderDevice.DeviceName}");
                else if (book is Novel nv)
                    sb.Append($";Protagonist:{nv.Protagonist};NarrativeStyle:{nv.NarrativeStyle}");

                sb.AppendLine();
            }

            File.WriteAllText(FullFilePath, sb.ToString());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Books saved to file: {FullFilePath}");
            Console.ResetColor();
        }

        public List<Book> LoadBooks()
        {
            List<Book> books = new List<Book>();

            if (!File.Exists(FullFilePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No file found to load books.");
                Console.ResetColor();
                return books;
            }

            string[] lines = File.ReadAllLines(FullFilePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var parts = line.Split(';');
                    var type = parts[0].Split(':')[1];
                    var dict = new Dictionary<string, string>();
                    for (int i = 1; i < parts.Length; i++)
                    {
                        var index = parts[i].IndexOf(':');
                        if (index != -1)
                        {
                            string key = parts[i].Substring(0, index);
                            string value = parts[i].Substring(index + 1);
                            dict[key] = value;
                        }
                    }

                    int id = int.Parse(dict["Id"]);
                    string title = dict["Title"];
                    string author = dict["Author"];
                    int pages = int.Parse(dict["Pages"]);
                    double priceValue = double.Parse(dict["Price"]);
                    Currency currency = Enum.Parse<Currency>(dict["Currency"]);
                    DateTime publishDate = DateTime.Parse(dict["Published"]);
                    Genre genre = Enum.Parse<Genre>(dict["Genre"]);
                    bool isAvailable = bool.Parse(dict["Available"]);

                    Price price = new Price(priceValue, currency);
                    Book book = null;

                    switch (type)
                    {
                        case "Textbook":
                            book = new Textbook(title, author, pages, price, publishDate, genre, isAvailable,
                                                dict["Subject"], dict["EducationalLevel"]);
                            break;

                        case "EBook":
                            double fileSize = double.Parse(dict["FileSizeMB"]);
                            Device device = new Device(dict["ReaderDevice"], "GenericOS");
                            book = new EBook(title, author, pages, price, publishDate, genre, isAvailable,
                                             fileSize, device);
                            break;

                        case "Novel":
                            book = new Novel(title, author, pages, price, publishDate, genre, isAvailable,
                                             dict["Protagonist"], dict["NarrativeStyle"]);
                            break;
                    }

                    if (book != null)
                    {
                        typeof(Book).GetProperty("Id").SetValue(book, id);
                        books.Add(book);
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error parsing line: {line}");
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Successfully loaded {books.Count} books.");
            Console.ResetColor();

            return books;
        }
    }
}
