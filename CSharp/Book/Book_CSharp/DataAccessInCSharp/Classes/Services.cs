using DataAccessInCSharp;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class WarehouseService
    {
        private readonly WareHouseDbContext _context;

        public WarehouseService()
        {
            _context = new WareHouseDbContext();
        }

        public void PrintAllOrders()
        {
            var orders = _context.Orders.ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine($"Customer ID: {order.CustomerId}");
                Console.WriteLine($"Shipping Provider ID: {order.ShippingProviderId}");
                Console.WriteLine(new string('-', 40));
            }
        }

        public void PrintAllOrdersWithCustomer()
        {
            var orders = _context.Orders
                .Include(o => o.Customer)
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine($"Customer ID: {order.CustomerId}");
                Console.WriteLine($"Customer Name: {order.Customer.Name}");
                Console.WriteLine($"Customer Phone: {order.Customer.PhoneNumber}");
                Console.WriteLine($"Customer Country: {order.Customer.Country}");
                Console.WriteLine(new string('-', 40));
            }
        }

        public void PrintDetailedOrders()
        {
            var orders = _context.Orders
                .Include(order => order.Customer)
                .Include(order => order.ShippingProvider)
                .Include(order => order.LineItems)
                    .ThenInclude(lineItem => lineItem.Item)
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine($"Customer: {order.Customer.Name}");
                Console.WriteLine($"Shipping Provider: {order.ShippingProvider.Name}");
                Console.WriteLine("Line Items:");

                foreach (var lineItem in order.LineItems)
                {
                    Console.WriteLine($"\tItem ID: {lineItem.ItemId}");
                    Console.WriteLine($"\tItem Name: {lineItem.Item.Name}");
                    Console.WriteLine($"\tQuantity: {lineItem.Quantity}");
                    Console.WriteLine(new string('-', 20));
                }

                Console.WriteLine(new string('=', 40));
            }
        }
        public void PrintOrdersFromSpecificCountry()
        {
            var orders = _context.Orders
                .Include(o => o.Customer)
                .Where(o => o.Customer.Country == "Sweden")
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}, Customer: {order.Customer.Name}, Country: {order.Customer.Country}");
            }
        }
        public void SearchCustomersByName(string keyword)
        {
            var customers = _context.Customers
                .Where(c => c.Name.Contains(keyword))
                .ToList();

            if (customers.Any())
            {
                foreach (var customer in customers)
                {
                    Console.WriteLine($"Customer: {customer.Name}, Phone: {customer.PhoneNumber}");
                }
            }
            else
            {
                Console.WriteLine("No customer found.");
            }
        }


        public void GetCustomerWithOrders(string phoneNumber)
        {
            var customer = _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefault(c => c.PhoneNumber == phoneNumber);

            if (customer != null)
            {
                Console.WriteLine($"Customer: {customer.Name}, Phone: {customer.PhoneNumber}");
                Console.WriteLine("Orders:");
                foreach (var order in customer.Orders)
                {
                    Console.WriteLine($"\tOrder ID: {order.Id}");
                }
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }

        public void AddCustomers()
        {
            var newCustomers = new List<Customer>
            {
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Name = "Anam Fatima",
                    Address = "Layyah",
                    PostalCode = "54000",
                    Country = "Pakistan",
                    PhoneNumber = "0300-1234567"
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Name = "Sara Malik",
                    Address = "Karachi",
                    PostalCode = "75000",
                    Country = "Pakistan",
                    PhoneNumber = "0312-9876543"
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Name = "Hashim Hassan",
                    Address = "Islamabad",
                    PostalCode = "44000",
                    Country = "Pakistan",
                    PhoneNumber = "0333-4567890"
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Name = "Ayesha Fatima",
                    Address = "Multan",
                    PostalCode = "60000",
                    Country = "Pakistan",
                    PhoneNumber = "0345-1122334"
                }
            };

            _context.Customers.AddRange(newCustomers);
            _context.SaveChanges();

            Console.WriteLine("Customers added successfully.");
        }

        public void UpdateCustomerPhoneNumber(string name, string newPhoneNumber)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Name == name);

            if (customer != null)
            {
                customer.PhoneNumber = newPhoneNumber;
                _context.SaveChanges();
                Console.WriteLine($"Phone number updated for {customer.Name}.");
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }

        public void DeleteCustomersFromName(string name)
        {
            var customersToDelete = _context.Customers
                .Where(c => c.Name == name)
                .ToList();

            if (customersToDelete.Any())
            {
                _context.Customers.RemoveRange(customersToDelete);
                _context.SaveChanges();
                Console.WriteLine($"{customersToDelete.Count} customer(s) deleted.");
            }
            else
            {
                Console.WriteLine($"No customers found with name {name}.");
            }
        }


    }
}
