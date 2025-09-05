using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace String_Manipulation_And_Regex.Classes
{
    internal partial class Utilities
    {
        // language=regex
        private const string Pattern = @"\[(?<data>.*?)\]";
        // To ensure it is compiled once
        //private static Regex customerregex = new(Pattern, 
        //    RegexOptions.Compiled, TimeSpan.FromSeconds(1));

        // Regex Source generator
        [GeneratedRegex(Pattern, RegexOptions.None, 1000)]
        private static partial Regex customerregex();
        public static CultureInfo AddCulture()
        {
            var appCulture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = appCulture;
            return appCulture;
        }

        public static void Welcome()
        {
            Console.Clear();

            Console.WriteLine("\"Welcome to the Book Entry System!\"\n");
            Console.WriteLine("\tLet's get started with adding a new book.\n");
            Console.WriteLine(@"This is the ""world"" of books");
            Console.WriteLine("--------------------------------------------------\n");
        }

        public static (string? title, string? author, string? genre) AcceptBookDetails()
        {
            Console.Write("Book Title: ");
            var title = Console.ReadLine();

            Console.Write("Author: ");
            var author = Console.ReadLine();

            Console.Write("Genre: ");
            var genre = Console.ReadLine();

            return (title, author, genre);
        }

        public static bool ValidateBookDetails(string? title, string? author, string? genre)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author) ||
                string.IsNullOrWhiteSpace(genre))
            {
                Console.Clear();
                Console.WriteLine("ERROR: You must supply the book title, author, and genre.");
                Console.WriteLine("Press any key to restart the application.");
                Console.ReadKey();
                return false;
            }

            return true;
        }

        public static void PrintCredits()
        {
            var credits = $$"""
            {-- Book Catalog System --}
            Copyright © {{DateTime.Now.Year}}
            Developed By: Anam Fatima
            {----------------------------------}
            """;

            Console.Clear();
            Console.WriteLine(credits);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }

        // Parsing book sales row string into structured data
        public static bool TryParseBookSalesRow(string row, CultureInfo culture, out BookSalesData? data)
        {
            data = null;

            // Split row by '|' character → string.Split()
            var parts = row.Split('|');
            if (parts.Length != 7)
                return false;

            // Trim all parts → string.Trim()
            for (int i = 0; i < parts.Length; i++)
                parts[i] = parts[i].Trim();

            string title = parts[0];

            // TryParse quantity (long)
            if (!long.TryParse(parts[1], NumberStyles.Number, culture, out long quantity))
                return false;

            // Remove currency symbol → string.Replace()
            string cleanPrice = parts[2].Replace("£", "").Trim();
            if (!decimal.TryParse(cleanPrice, NumberStyles.Currency, culture, out decimal price) || price < 0)
                return false;

            // TryParse tax percent (int)
            if (!int.TryParse(parts[3], NumberStyles.Number, culture, out int tax) || tax < 0 || tax > 100)
                return false;

            // TryParse date and time (DateTimeOffset)
            if (!DateTimeOffset.TryParse(parts[4], culture, DateTimeStyles.AssumeLocal, out DateTimeOffset dateTime))
                return false;

            string isbnEdition = parts[5];
            string category = parts[6];

            data = new BookSalesData
            {
                Title = title,
                Quantity = quantity,
                Price = price,
                TaxPercent = tax,
                SaleDateTime = dateTime,
                IsbnAndEdition = isbnEdition,
                Category = category
            };

            return true;
        }

        public static bool TryParseBookSalesRowWithRegex(string row, CultureInfo culture, out BookSalesData? data)
        {
            data = null;

            // Regular expression to match exactly 7 columns, ending in a category code and description
            var pattern = @"^\d+\s+(?:(?<parts>[^|]+)\s*\|\s*){6}(?<parts>(?<code>[A-Za-z]{3}\d{3})\s*:\s*(?<desc>.+))$";

            var match = Regex.Match(row, pattern);

            if (!match.Success)
                return false;

            // Get the 7 captured parts
            var partsGroup = match.Groups["parts"];
            if (partsGroup.Captures.Count != 7)
                return false;

            // Extract individual column values from captures
            string title = partsGroup.Captures[0].Value.Trim();
            string quantityStr = partsGroup.Captures[1].Value.Trim();
            string priceStr = partsGroup.Captures[2].Value.Replace("£", "").Trim(); // remove currency
            string taxStr = partsGroup.Captures[3].Value.Trim();
            string dateTimeStr = partsGroup.Captures[4].Value.Trim();
            string isbnEdition = partsGroup.Captures[5].Value.Trim();
            string category = partsGroup.Captures[6].Value.Trim();

            // Parse numeric and date values using TryParse with culture
            if (!long.TryParse(quantityStr, NumberStyles.Number, culture, out long quantity))
                return false;

            if (!decimal.TryParse(priceStr, NumberStyles.Currency, culture, out decimal price) || price < 0)
                return false;

            if (!int.TryParse(taxStr, NumberStyles.Number, culture, out int tax) || tax < 0 || tax > 100)
                return false;

            if (!DateTimeOffset.TryParse(dateTimeStr, culture, DateTimeStyles.AssumeLocal, out DateTimeOffset saleDate))
                return false;

            // Final assignment
            data = new BookSalesData
            {
                Title = title,
                Quantity = quantity,
                Price = price,
                TaxPercent = tax,
                SaleDateTime = saleDate,
                IsbnAndEdition = isbnEdition,
                Category = category
            };

            return true;
        }

        public static void Readingandparsing() {
            var appCulture = CultureInfo.CreateSpecificCulture("en-US");
            // Processing and Parsing Strings
            List<BookSalesData> books = new List<BookSalesData>();
            var filePath = @"C:\Users\anam.fatima\Desktop\SperidianInternship\CSharp\Book\Book_CSharp\String Manipulation And Regex\Data\Booksdata.txt";
            string[] lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                BookSalesData? data = null;
                if (Utilities.TryParseBookSalesRow(line, appCulture, out data))
                {
                    books.Add(data);
                }
            }

            Console.WriteLine("\nParsed Book Entries:\n");
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            // Processing and Parsing Strings Using Regex Expression
            List<BookSalesData> books2 = new List<BookSalesData>();
            string[] lines2 = File.ReadAllLines(filePath);
            int i = 1;
            foreach (var line in lines2)
            {
                BookSalesData? data = null;
                if (Utilities.TryParseBookSalesRowWithRegex(line, appCulture, out data))
                {
                    books2.Add(data);
                }
                else
                {
                    Console.WriteLine($"Skipped (Regex didn't match) at Row: {i}");
                }
                i += 1;
            }

            Console.WriteLine("\nParsed Book Entries Using Regex:\n");
            foreach (var book in books2)
            {
                Console.WriteLine(book);
            }
        }

        public static void ComparisonOfStrings()
        {
            Console.WriteLine("String Comparison:\n");

            string str1 = "Book";
            string str2 = "book";

            // Case-sensitive comparison
            bool caseSensitiveResult = string.Equals(str1, str2, StringComparison.Ordinal);
            Console.WriteLine($"Case-Sensitive Comparison: \"{str1}\" vs \"{str2}\" → {caseSensitiveResult}");

            // Case-insensitive comparison
            bool caseInsensitiveResult = string.Equals(str1, str2, StringComparison.OrdinalIgnoreCase);
            Console.WriteLine($"Case-Insensitive Comparison: \"{str1}\" vs \"{str2}\" → {caseInsensitiveResult}");
        }

        public static void ExtractBracketedData(string row)
        {

            //var matches = customerregex.Matches(row);
            //var matches = Regex.Matches(row, Pattern, 
            //    RegexOptions.None, TimeSpan.FromSeconds(1));

            //using Regex Source Generators
            var matches = customerregex().Matches(row);

            if (matches.Count == 4)
            {
                string customerCode = matches[0].Groups["data"].Value;
                string itemCode = matches[1].Groups["data"].Value;
                if (!Guid.TryParseExact(itemCode, "D", out Guid customerGuid))
                {
                    // UnSuccessfully parsed the GUID
                    Console.WriteLine("Invalid format: Item Code does not have correct format.");
                    return;
                }
                string quantity = matches[2].Groups["data"].Value;
                string price = matches[3].Groups["data"].Value;
                Console.WriteLine($"Customer Code: {customerCode}");
                Console.WriteLine($"Item Code: {customerGuid}");
                Console.WriteLine($"Quantity: {quantity}");
                Console.WriteLine($"Price: {price}");
            }
            else
            {
                Console.WriteLine("Invalid format: expected exactly 4 values inside brackets.");
            }
        }

        public static void CompareCustomerCodes()
        {
            string regularCustomerStartCode = "BA";

            string[] sampleCodes = { "AA", "BA", "BB", "ZZ", "AB" };

            foreach (var customerCode in sampleCodes)
            {
                int comparison = string.CompareOrdinal(customerCode, regularCustomerStartCode);

                if (comparison < 0)
                {
                    Console.WriteLine($"{customerCode} → Priority Customer (comes before {regularCustomerStartCode})");
                }
                else
                {
                    Console.WriteLine($"{customerCode} → Regular Customer (comes after or equal to {regularCustomerStartCode})");
                }
            }
        }

        public static void SortStringsIgnoreCase()
        {
            List<string> fruits = new List<string>
            {
                "banana",
                "Apple",
                "cherry",
                "apple",
                "Banana"
            };

            // Sort the list using OrdinalIgnoreCase comparer
            //fruits.Sort(StringComparer.OrdinalIgnoreCase);

            // Creating Culture aware, case-insensitive comaprer for English
            var danishCulture = CultureInfo.GetCultureInfo("en-US");
            var stringComparer = StringComparer.Create(danishCulture, ignoreCase: true);

            // Use SortedSet with the custom string comparer
            var sortedFruits = new SortedSet<string>(fruits, stringComparer);
            Console.WriteLine("Sorted fruits (case-insensitive):");
            foreach (var fruit in sortedFruits)
            {
                Console.WriteLine(fruit);
            }
        }

        public static void StringSearching()
        {
            // Sample input string
            string input = "Welcome to the world of .NET!";

            Console.WriteLine($"Input: {input}\n");

            // 1. Check if string starts with or ends with a specific word/character
            if (input.StartsWith("Welcome"))
                Console.WriteLine("The string starts with 'Welcome'");

            if (input.EndsWith("!"))
                Console.WriteLine("The string ends with '!'");

            // 2. Check if string contains a specific word/character
            if (input.Contains("world"))
                Console.WriteLine("The string contains the word 'world'");

            if (input.Contains('.'))
                Console.WriteLine("The string contains a period '.'");

            // 3. Locate positions using IndexOf and LastIndexOf
            int indexOfNet = input.IndexOf(".NET");
            if (indexOfNet != -1)
                Console.WriteLine($".NET found at index {indexOfNet}");

            int lastIndexOfO = input.LastIndexOf('o');
            if (lastIndexOfO != -1)
                Console.WriteLine($"Last occurrence of 'o' is at index {lastIndexOfO}");

            // 4. Extract substring (e.g., get "world")
            int start = input.IndexOf("world");
            if (start != -1)
            {
                string extracted = input.Substring(start, "world".Length);
                Console.WriteLine($"Extracted substring: {extracted}");
            }

            // 5. Check for whitespace and non-whitespace characters
            foreach (char c in input[..5])
            {
                if (char.IsWhiteSpace(c))
                {
                    Console.WriteLine($"'{c}' is a whitespace character.");
                }
                else
                {
                    Console.WriteLine($"'{c}' is NOT a whitespace character.");
                }
            }
        }

        public static void CleanAndNormalizeCodes()
        {
            var lines = new List<string>
    {
        "123- ABC ",
        "INVALIDCODE_SKU",
        "123 - SKU",
        "123-SKU-INVALID",
        "123 - b#AC65 (BBA)",
        " 123 - B#Ac65 ( BBA ) ",
        "123A-SKU"
    };

            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();

                if (line.Count(c => c == '-') != 1)
                {
                    Console.WriteLine($"Invalid Format → {rawLine}");
                    continue;
                }

                var parts = line.Split('-');
                if (parts.Length != 2)
                {
                    Console.WriteLine($"Invalid Format → {rawLine}");
                    continue;
                }

                string code = parts[0].Trim();
                string rightPart = parts[1].Trim();

                if (!code.All(char.IsDigit))
                {
                    Console.WriteLine($"Invalid Code → {rawLine}");
                    continue;
                }

                if (rightPart.Contains('#') && rightPart.Contains('(') && rightPart.Contains(')'))
                {
                    // Extended format validation
                    int hashIndex = rightPart.IndexOf('#');
                    int openParen = rightPart.LastIndexOf('(');
                    int closeParen = rightPart.LastIndexOf(')');

                    if (hashIndex == -1 || openParen == -1 || closeParen == -1 || closeParen <= openParen)
                    {
                        Console.WriteLine($"Invalid Content → {rawLine}");
                        continue;
                    }

                    string beforeHash = rightPart.Substring(0, hashIndex);
                    if (!beforeHash.Any(char.IsUpper))
                    {
                        Console.WriteLine($"Invalid (No uppercase before '#') → {rawLine}");
                        continue;
                    }

                    string sku = rightPart.Substring(openParen + 1, closeParen - openParen - 1).Trim();

                    if (!sku.All(char.IsLetterOrDigit))
                    {
                        Console.WriteLine($"Invalid SKU → {rawLine}");
                        continue;
                    }

                    Console.WriteLine($"Valid → Code: {code}, SKU: {sku.ToUpper()}");
                }
                else
                {
                    // Basic format validation: expect SKU without extra symbols
                    string sku = rightPart.Trim();

                    if (!sku.All(char.IsLetterOrDigit))
                    {
                        Console.WriteLine($"Invalid SKU → {rawLine}");
                        continue;
                    }

                    Console.WriteLine($"Valid → Code: {code}, SKU: {sku.ToUpper()}");
                }
            }
        }


        public static void CleanAndNormalizeCodesWithRegex()
        {
            var lines = new List<string>
            {
                "123- ABC ",
                "INVALIDCODE_SKU",
                "123 - SKU",
                "123-SKU-INVALID",
                "123 - b#AC65 (BBA)",
                " 123 - B#Ac65 ( BBA ) ",
                "123A-SKU"
            };  

            string combinedPattern = @"^\s*(?<code>\d+)\s*-\s*(?:(?=[^#()]*[A-Z])[^#()]*#[^()]*\(\s*(?<sku>[A-Za-z0-9]+)\s*\)|(?<sku>[A-Za-z0-9]+))\s*$";

            foreach (var rawLine in lines)
            {
                Match match = Regex.Match(rawLine, combinedPattern);

                if (match.Success)
                {
                    string code = match.Groups["code"].Value.Trim();
                    string sku = match.Groups["sku"].Value.Trim().ToUpper();
                    Console.WriteLine($"Valid → Code: {code}, SKU: {sku}");
                }
                else
                {
                    Console.WriteLine($"Invalid → {rawLine}");
                }
            }
        }

        public static void CombineAndFormatStrings()
        {
            // Concatenate strings using + operator
            string firstName = "Anam";
            string lastName = "Fatima";
            string fullName = firstName + " " + lastName;
            Console.WriteLine("Concatenated (+): " + fullName);

            // Format numbers and dates
            double amount = 12345.6789;
            DateTime now = DateTime.Now;
            Console.WriteLine("Formatted Number (Currency): " + amount.ToString("C"));
            Console.WriteLine("Formatted Date (Full): " + now.ToString("dddd, dd MMM yyyy"));

            // Apply composite formatting
            string composite = string.Format("Name: {0}, Date: {1:yyyy-MM-dd}", fullName, now);
            Console.WriteLine("Composite Format: " + composite);

            // Use formatting components (alignment and decimals)
            string formattedComponent = string.Format("Amount: {0,10:N2}", amount); // Right-align with 2 decimals
            Console.WriteLine("Formatted Component: " + formattedComponent);

            // Static methods: string.Concat and string.Join
            string[] items = { "Apple", "Banana", "Cherry" };
            Console.WriteLine("Concat: " + string.Concat(items));            // No separator
            Console.WriteLine("Join: " + string.Join(", ", items));          // With comma separator

            // String interpolation
            string city = "Karachi";
            int temp = 37;
            Console.WriteLine($"Interpolated: It's {temp}°C in {city} today.");

            // Culture-specific formatting (e.g., French and Pakistani cultures)
            var frenchCulture = new CultureInfo("fr-FR");
            var pakistaniCulture = new CultureInfo("ur-PK");

            // Currency and date formatted using French culture
            Console.WriteLine("French Format (Currency): " + amount.ToString("C", frenchCulture));
            Console.WriteLine("French Format (Date): " + now.ToString("D", frenchCulture));

            // Currency and date formatted using Pakistani culture
            Console.WriteLine("Pakistani Format (Currency): " + amount.ToString("C", pakistaniCulture));
            Console.WriteLine("Pakistani Format (Date): " + now.ToString("D", pakistaniCulture));
        }

        public static void StringBuilderAndRegex()
        {
            // Initial capacity helps reduce memory reallocations
            StringBuilder sb = new StringBuilder(capacity: 10000);

            // Append data
            for (int i = 1; i <= 1000; i++)
            {
                sb.Append("Line number: ");
                sb.Append(i);
                sb.AppendLine(); // Appends newline
            }

            // Remove last 20 characters
            if (sb.Length >= 20)
            {
                sb.Remove(sb.Length - 20, 20);
            }

            // Convert to final string
            string finalResult = sb.ToString();
            Console.WriteLine("FinalString: " + finalResult);

            // Apply Regex with multiline mode
            // ^ and $ will match start/end of each line instead of whole text
            string pattern = @"^Line number: 5\d{2}\s*$";
            var matches = Regex.Matches(finalResult, pattern, RegexOptions.Multiline);
            Console.WriteLine($"Regex multiline match count: {matches.Count}");
        }
    }
}