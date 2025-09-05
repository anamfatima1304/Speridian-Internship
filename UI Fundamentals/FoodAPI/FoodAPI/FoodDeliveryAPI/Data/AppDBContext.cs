using FoodDeliveryAPI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodAPI
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Special> Specials { get; set; }
        public DbSet<PopularItem> PopularItems { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Anam Fatima", Email = "anam@example.com", Password = "password123" },
            new User { Id = 2, FullName = "Fatima Khan", Email = "fatima@example.com", Password = "123456" },
            new User { Id = 3, FullName = "Ahmad Hassan", Email = "ahmad@example.com", Password = "123456" }
        );

            // Specials
            modelBuilder.Entity<Special>().HasData(
                new Special { Id = 1, Image = "images/s-img-1.jpg", Icon = "images/s-1.png", Title = "tasty burger", Description = "in our Tasty Burger, a perfect blend of succulent, premium beef, fresh, crisp vegetables, and our signature sauce, all nestled in a perfectly toasted bun. Each bite promises a burst of mouthwatering flavors that will leave you craving more. Experience burger perfection today!" },
                new Special { Id = 2, Image = "images/s-img-2.jpg", Icon = "images/s-2.png", Title = "tasty pizza", Description = "Savor our Tasty Pizza, crafted with a crispy, golden crust, rich tomato sauce, and the finest, freshest toppings. Melted cheese and a perfect blend of herbs make every slice a delightful experience. Enjoy a slice of pizza perfection!" },
                new Special { Id = 3, Image = "images/s-img-3.jpg", Icon = "images/s-3.png", Title = "cold ice-cream", Description = "Treat yourself to our Cold Ice Cream, a creamy, dreamy delight that melts in your mouth. Choose from a variety of rich, indulgent flavors, each crafted to perfection. Refreshingly cool and irresistibly smooth, it's the perfect treat for any time of day." },
                new Special { Id = 4, Image = "images/s-img-4.jpg", Icon = "images/s-4.png", Title = "cold drinks", Description = "Quench your thirst with our Cold Drinks, a refreshing selection of beverages that offer a burst of cool, invigorating flavors. Whether you prefer classic sodas, sparkling waters, or fruity refreshments, each sip is a delightful way to stay cool and refreshed. Enjoy the chill!" },
                new Special { Id = 5, Image = "images/s-img-5.jpg", Icon = "images/s-5.png", Title = "tasty sweets", Description = "Delight in our Tasty Sweets, a heavenly assortment of desserts crafted to satisfy your sweet tooth. From decadent cakes and pastries to creamy puddings and confections, each treat is made with the finest ingredients for an indulgent experience. Enjoy the sweetness in every bite!" },
                new Special { Id = 6, Image = "images/s-img-6.jpg", Icon = "images/s-6.png", Title = "tasty breakfast", Description = "Start your day right with our Tasty Breakfast, featuring a delicious array of morning favorites. From fluffy pancakes and golden waffles to hearty omelets and fresh fruit bowls, every dish is made to energize and satisfy. Enjoy a breakfast that's both delicious and nourishing!" }
            );

            // Popular Items
            modelBuilder.Entity<PopularItem>().HasData(
                new PopularItem { Id = 1, Price = "₹150 - ₹450", Image = "images/p-1.jpg", Alt = "burger", Title = "tasty burger" },
                new PopularItem { Id = 2, Price = "₹500 - ₹2100", Image = "images/p-2.jpg", Alt = "cakes", Title = "tasty cakes" },
                new PopularItem { Id = 3, Price = "₹50 - ₹400", Image = "images/p-3.jpg", Alt = "sweets", Title = "tasty sweets" },
                new PopularItem { Id = 4, Price = "₹30 - ₹600", Image = "images/p-4.jpg", Alt = "cupcakes", Title = "tasty cupcakes" },
                new PopularItem { Id = 5, Price = "₹40 - ₹120", Image = "images/p-5.jpg", Alt = "drinks", Title = "cold drinks" },
                new PopularItem { Id = 6, Price = "₹35 - ₹380", Image = "images/p-6.jpg", Alt = "ice-cream", Title = "tasty ice-creams" }
            );

            // Gallery Items
            modelBuilder.Entity<GalleryItem>().HasData(
                new GalleryItem { Id = 1, Image = "images/g-1.jpg", Title = "Zinger Burger", Description = "Absolutely delicious! The Tasty Burger was juicy and flavorful, easily the best burger I've had in a long time." },
                new GalleryItem { Id = 2, Image = "images/g-3.jpg", Title = "Paratha Role", Description = "Paratha Role here is amazing! They were fluffy, and packed with fresh ingredients. A great way to start the day!" },
                new GalleryItem { Id = 3, Image = "images/g-4.jpg", Title = "Cup Cake", Description = "The cupcakes from TastyBites are absolutely delightful! They're moist, flavorful, and beautifully decorated. Each bite is a little piece of heaven. I can't resist ordering them for every special occasion!" },
                new GalleryItem { Id = 4, Image = "images/g-5.jpg", Title = "Sweets", Description = "The Tasty Sweets are simply divine. Every bite of the cake was moist and delicious. A real treat!" },
                new GalleryItem { Id = 5, Image = "images/p-5.jpg", Title = "Cold Drinks", Description = "The Cold Drinks are so refreshing and full of flavor. They were the perfect complement to my meal." },
                new GalleryItem { Id = 6, Image = "images/g-8.jpg", Title = "Chocolate", Description = "Tasty chocolate from TastyBites are simply delicious! They never fail to satisfy my sweet cravings. Perfect for indulging or sharing with friends." },
                new GalleryItem { Id = 7, Image = "images/p-6.jpg", Title = "Cold Ice Cream", Description = "Cold Ice Cream from TastyBites is a real treat! Creamy, smooth, and oh-so-satisfying. Whether you're cooling off on a hot day or just need a sweet pick-me-up, their ice cream hits the spot every time. Definitely a must-try!" }
            );

            // Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, Image = "images/pic1.png", Name = "Fatima Fareed", Stars = 4, Text = "The Tasty Sweets are simply divine. Every bite of the cake was moist and delicious. A real treat!" },
                new Review { Id = 2, Image = "images/pic2.webp", Name = "Hassan Ali", Stars = 4, Text = "TastyBites breakfast is truly satisfying! They always hit the spot for me." },
                new Review { Id = 3, Image = "images/pic3.jpg", Name = "Qurat Ul Ain", Stars = 4, Text = "It's the ultimate comfort food to start your day with. Highly recommend!" }
            );
        }
    }
}
