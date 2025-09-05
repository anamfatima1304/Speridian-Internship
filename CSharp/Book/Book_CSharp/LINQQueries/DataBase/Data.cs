using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace LINQQueries
{
    public class BookStoreContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("BookStoreLINQDB");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var authors = Enumerable.Range(1, 10).Select(i =>
                new Author { AuthorId = i, Name = $"Author {i}" }).ToList();

            var books = Enumerable.Range(1, 100).Select(i =>
                new Book
                {
                    BookId = i,
                    Title = $"Book {i}",
                    Genre = i % 2 == 0 ? "Fiction" : "Non-Fiction",
                    Price = (decimal)(100 + i * 1.5),
                    AuthorId = authors[i % authors.Count].AuthorId
                }).ToList();

            var orders = Enumerable.Range(1, 60).Select(i =>
                new Order
                {
                    OrderId = i,
                    BookId = books[i % books.Count].BookId,
                    Quantity = i % 5 + 1,
                    OrderDate = DateTime.Now.AddDays(-i),
                    CustomerName = $"Customer {i % 12 + 1}"
                }).ToList();

            modelBuilder.Entity<Author>().HasData(authors);
            modelBuilder.Entity<Book>().HasData(books);
            modelBuilder.Entity<Order>().HasData(orders);
        }
    }

    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; } = "";
        public ICollection<Book>? Books { get; set; }
    }

    //public class Book
    //{
    //    public int BookId { get; set; }
    //    public string Title { get; set; } = "";
    //    public string Genre { get; set; } = "";
    //    public decimal Price { get; set; }
    //    public int AuthorId { get; set; }
    //    public Author? Author { get; set; }
    //    public ICollection<Order>? Orders { get; set; }
    //}

    public class Order
    {
        public int OrderId { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = "";
    }
}
