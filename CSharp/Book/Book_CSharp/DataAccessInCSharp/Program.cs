using DataAccessInCSharp;

var service = new WarehouseService();
using var context = new WareHouseDbContext();
var logoService = new LogoService();

#region Consuming_Data

// Fetching all the Orders
service.PrintAllOrders();

// Using include to also fetch customers
service.PrintAllOrdersWithCustomer();

// Adding line items using ThenInclude
service.PrintDetailedOrders();

#endregion

#region Query for Data With LINQ

//// Using Where Query
//service.PrintOrdersFromSpecificCountry();

//// Using Contains
//service.SearchCustomersByName("ab");

//// Using FirstOrDefault
//service.GetCustomerWithOrders("+46 111 111 111");
#endregion

#region Editing Data

// Adding New Data
//service.AddCustomers();

// Updating existing Data
//service.UpdateCustomerPhoneNumber("Anam Fatima", "0300-1111111");

// Deleting Data
//service.DeleteCustomersFromName("Sara Malik"); ;

#endregion

#region ADO.NET

//var ADOservice = new WarehouseAdoService();

//// Test database connection
//ADOservice.TestConnection();

//// Insert a new customer
//ADOservice.InsertCustomer("Fatima Zahra", "45 Sunset Avenue", "75000", "Pakistan", "0300-1234567");

//// Retrieve and print all customers
//ADOservice.GetAllCustomers();

//// Update customer name (replace with actual Guid)
//ADOservice.UpdateCustomerName(new Guid("fb36ca25-ce3e-4fa8-800a-8748a38ad7b5"), "Updated Name");

//// Delete customer by ID (replace with actual Guid)
//ADOservice.DeleteCustomer(new Guid("fb36ca25-ce3e-4fa8-800a-8748a38ad7b5"));

#endregion

#region Repository
//// Initialize DbContext
//// Create the repository
//var customerRepo = new CustomerRepository(context, logoService);

//// Add a new customer
//var newCustomer = new Customer
//{
//    Id = Guid.NewGuid(),
//    Name = "Ali Raza",
//    Address = "House 12, Lahore",
//    PostalCode = "54000",
//    Country = "Pakistan",
//    PhoneNumber = "03001234567"
//};
//customerRepo.Add(newCustomer);
//customerRepo.SaveChanges();
//Console.WriteLine("New customer added.");

//// Fetch the customer by ID
//var fetchedCustomer = customerRepo.Get(newCustomer.Id);
//Console.WriteLine($"Fetched: {fetchedCustomer.Name} - {fetchedCustomer.PhoneNumber}");

//// Update the customer
//fetchedCustomer.PhoneNumber = "03007654321";
//customerRepo.Update(fetchedCustomer);
//customerRepo.SaveChanges();
//Console.WriteLine("Customer updated.");

//// List all customers
//Console.WriteLine("All Customers:");
//foreach (var c in customerRepo.All())
//{
//    Console.WriteLine($"{c.Name} ({c.PhoneNumber})");
//}

//// Find customers whose name contains 'Ali'
//Console.WriteLine("Search: Name contains 'Ali'");
//var found = customerRepo.Find(c => c.Name.Contains("Ali"));
//foreach (var c in found)
//{
//    Console.WriteLine(c.Name);
//}

#endregion

#region UnitOfWork
//var uow = new UnitOfWork(context);

//// Add a customer
//var newCustomer = new Customer
//{
//    Id = Guid.NewGuid(),
//    Name = "Zoya Fatima",
//    Address = "Karachi",
//    PostalCode = "74000",
//    Country = "Pakistan",
//    PhoneNumber = "03111234567"
//};
//uow.Customers.Add(newCustomer);
//uow.Complete(); // Commit changes

//// Get all customers
//foreach (var c in uow.Customers.All())
//{
//    Console.WriteLine($"{c.Name} - {c.PhoneNumber}");
//}

#endregion

#region LazyLoading
//var logoService = new LogoService(); 

//var customers = context.Customers.ToList();

//foreach (var customer in customers)
//{
//    customer.SetLogoLoader(c => logoService.GetLogo(c.Name)); // Calling loader
//    var logoBytes = customer.Logo; // load the logo
//    Console.WriteLine($"Customer: {customer.Name}, Logo size: {logoBytes?.Length ?? 0} bytes");
//}

#endregion

#region ValueHolder
//var customerRepo = new CustomerRepository(context, logoService);

//var customers = customerRepo.GetCustomersWithLazyLogos();

//foreach (var customer in customers)
//{
//    Console.WriteLine($"Customer: {customer.Name}, Logo size: {customer.Logo?.Length ?? 0} bytes");
//}

#endregion

#region VirtualProxies
//var customerRepo = new CustomerRepository(context, logoService);
//var proxies = customerRepo.GetCustomerProxies();

//foreach (var customer in proxies)
//{
//    Console.WriteLine($"Customer: {customer.Name}, Logo size: {customer.Logo?.Length ?? 0} bytes");
//}


#endregion

#region GhostObjects
//var customerRepo = new CustomerRepository(context, logoService);
//var ghost = customerRepo.GetGhost(new Guid("460c88db-bbd1-4b26-9b6e-0ee384e98f3b"));
//Console.WriteLine(ghost.Name); // Triggers lazy load
#endregion