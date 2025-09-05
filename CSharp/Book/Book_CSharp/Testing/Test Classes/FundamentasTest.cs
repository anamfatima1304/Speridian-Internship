using TheBookWorld;

namespace BookDemo1_Tests
{
    public class BookTests
    {
        [Fact]
        public void ConvertToJson_ReturnsValidJson()
        {
            // Arrange
            var book = new Book(
                "Test Book",
                "Test Author",
                123,
                19.99,
                new DateTime(2020, 1, 1),
                Genre.Fiction,
                true
            );

            // Act
            string json = book.ConvertToJson();

            // Assert
            Assert.Contains("Test Book", json);
            Assert.Contains("Test Author", json);
            Assert.Contains("0", json);
        }

        [Fact]
        public void ModifyValueAndReference_ChangesOnlyRefParameter()
        {
            // Arrange
            var book = new Book("Title", "Author", 100, 20, DateTime.Now, Genre.History, true);
            string title = "Original Title";
            string author = "Original Author";

            // Act
            book.ModifyValueAndReference(title, ref author);

            // Assert
            Assert.Equal("Original Title", title); // Not changed
            Assert.Equal("New Author", author);    // Changed
        }

        [Fact]
        public void DisplayInfo_DoesNotThrowException()
        {
            // Arrange
            var book = new Book("Silent Patient", "Alex Michaelides", 300, 29.99, DateTime.Now, Genre.Mystery, true);

            // Act & Assert
            var exception = Record.Exception(() => book.DisplayInfo());
            Assert.Null(exception); // It should run without throwing an exception
        }
    }
}