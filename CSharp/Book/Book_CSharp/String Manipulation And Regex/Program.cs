// Set Application Culture
using String_Manipulation_And_Regex.Classes;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

// Adding a culture to application
var appCulture = Utilities.AddCulture();

// Welcome message using Escape characters and Verbatim String Literal
Utilities.Welcome();

// Call the method to get Book details
var (title, author, genre) = Utilities.AcceptBookDetails();

// Validate the input in a loop until valid values are provided
while (!Utilities.ValidateBookDetails(title, author, genre))
{
    // If validation fails, prompt the again
    (title, author, genre) = Utilities.AcceptBookDetails();
}

Console.WriteLine($"Welcome, {author} {title} with genre {genre}is published!");

// Using raw strings and String interpolation
Utilities.PrintCredits();

// Reading Files and Parsing
Utilities.Readingandparsing();

// String Comparison
Utilities.ComparisonOfStrings();

// Regex Matches
Utilities.ExtractBracketedData("[CUST001] [a2345678-1234-4567-8901-abcdef123456] [5] [20.99]");

// Comparing using CompareOrdinal
Utilities.CompareCustomerCodes();

// Sorting Strings
Utilities.SortStringsIgnoreCase();

// Searching Strings
Utilities.StringSearching();

// CleanAndNormalizeCodes Using string Operations
Utilities.CleanAndNormalizeCodes();

// CleanAndNormalizeCodes With Regex (Look Ahead)
Utilities.CleanAndNormalizeCodesWithRegex();

// Combine And Format Strings
Utilities.CombineAndFormatStrings();

// String Builder and Multiline Regex
Utilities.StringBuilderAndRegex();
