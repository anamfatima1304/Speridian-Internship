using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ErrorHandling.Classes;

namespace Testing.Test_Classes
{
    public class TestingErrorHandling
    {
        [Fact]
        public void ThrowWhenUnsupportedOperation()
        {
            // Arrange
            var calculator = new ExceptionHandler();

            // Act & Assert
            var ex = Assert.Throws<CalculationOperationNotSupportedException>(() =>
                calculator.Calculate(5, 3, "+") // "+" is not supported
            );

            Assert.Equal("+", ex.Operation); // Check custom property
        }

        [Fact]
        public void ThrowBaseException_WhenDerivedExceptionIsThrown()
        {
            // Arrange
            var calculator = new ExceptionHandler();

            // Act & Assert
            var ex = Assert.ThrowsAny<CalculationException>(() =>
                calculator.Calculate(5, 3, "+")
            );

            Assert.IsType<CalculationOperationNotSupportedException>(ex); // Must be derived
        }

        [Fact]
        public void ExceptionHasCorrectMessageAndOperation()
        {
            // Arrange
            var calculator = new ExceptionHandler();

            // Act
            var ex = Assert.Throws<CalculationOperationNotSupportedException>(() =>
                calculator.Calculate(7, 2, "+")
            );

            // Assert
            Assert.Contains("Specified operation was out of the range of valid values.", ex.Message);
            Assert.Equal("+", ex.Operation);
        }
    }
}