using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedProgramming;

namespace Testing
{
    public class OOPTest
    {
                [Fact]
        public void Book_Id_ShouldBeAutoIncremented()
        {
            // Arrange
            var price = new Price(10.0, Currency.USD);

            var book1 = new Book("Book A", "Author A", 150, price, DateTime.Now, Genre.Fiction);
            var book2 = new Book("Book B", "Author B", 200, price, DateTime.Now, Genre.Mystery);

            // Assert
            Assert.True(book2.Id > book1.Id);
            Assert.Equal(book1.Id + 1, book2.Id);
        }

        [Fact]
        public void Book_Pages_ShouldDefaultTo100_WhenInvalid()
        {
            // Arrange
            var price = new Price(15.0, Currency.PKR);

            var book = new Book("Test Book", "Author", -10, price, DateTime.Now, Genre.Science);

            // Assert
            Assert.Equal(100, book.Pages); // Default value should be used
        }
    }
}