using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using DataAccessInCSharp; 
namespace Testing.Test_Classes
{
    public class CustomerRepositoryTests
    {
        [Fact]
        public void GetCustomer_Should_Return_Customer()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Customer>>();
            var customerId = Guid.NewGuid();
            var expectedCustomer = new Customer { Id = customerId, Name = "Alice" };

            mockRepo.Setup(r => r.Get(customerId)).Returns(expectedCustomer);

            // Act
            var result = mockRepo.Object.Get(customerId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Alice", result.Name);
        }

        [Fact]
        public void All_Should_Return_List_Of_Customers()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Customer>>();
            var customers = new List<Customer>
            {
                new Customer { Id = Guid.NewGuid(), Name = "John" },
                new Customer { Id = Guid.NewGuid(), Name = "Jane" }
            };

            mockRepo.Setup(r => r.All()).Returns(customers);

            // Act
            var result = mockRepo.Object.All();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, c => c.Name == "Jane");

            Assert.Contains(result, c => c.Name == "John");
        }
    }
}
