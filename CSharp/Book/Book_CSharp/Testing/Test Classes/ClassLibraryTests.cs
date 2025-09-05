using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary;

namespace Testing.Test_Classes
{
    public class ClassLibraryTests
    {
        [Fact]
        public void Add_ReturnsCorrectSum()
        {
            // Arrange
            int a = 5;
            int b = 7;

            // Act
            int result = Calculator.Add(a, b);

            // Assert
            Assert.Equal(12, result);
        }

        [Fact]
        public void AsHex_ReturnsCorrectHexString()
        {
            // Arrange
            int input = 255;

            // Act
            string hexResult = Calculator.AsHex(input);

            // Assert
            Assert.StartsWith("FF", hexResult); // "FF from .NET X"
        }

        // Allowing internal methos to be tested
        [Fact]
        public void Division_ReturnsCorrectQuotient()
        {
            // Arrange
            int a = 10, b = 2;

            // Act
            double result = Calculator.Divide(a, b);

            // Assert
            Assert.Equal(5.0, result);
        }

    }
}