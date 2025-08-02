using Eva.Domain._Entities;
using Eva.Domain.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace Eva.WebApi
{
    public static class IntializeDatabase
    {

        public async static Task SeedDate(this WebApplication webaApp, ApplicationDbContext applicationDbContext)
        {
            if (!applicationDbContext.Category.Any())
            {
                var categories = new List<Categories>
                {
                    new() { CategoryName = "Fiction", Description = "Imaginative or invented stories", CategoryOrder = 1 },
                    new() { CategoryName = "Science", Description = "Books about scientific concepts", CategoryOrder = 2 },
                    new() { CategoryName = "Biography", Description = "Life stories of real people", CategoryOrder = 3 },
                    new() { CategoryName = "Self-Help", Description = "Personal development and self-improvement", CategoryOrder = 4 },
                    new() { CategoryName = "History", Description = "Historical accounts and narratives", CategoryOrder = 5 },
                    new() { CategoryName = "Technology", Description = "Books about modern technologies and computing", CategoryOrder = 6 },
                    new() { CategoryName = "Philosophy", Description = "Books on thinking, logic, and meaning", CategoryOrder = 7 },
                    new() { CategoryName = "Health & Fitness", Description = "Books on well-being and exercise", CategoryOrder = 8 },
                    new() { CategoryName = "Business", Description = "Entrepreneurship and financial books", CategoryOrder = 9 },
                    new() { CategoryName = "Art & Design", Description = "Books on creativity and visual arts", CategoryOrder = 10 }
                };
                applicationDbContext.AddRange(categories);
                await applicationDbContext.SaveChangesAsync();

            }

            if (!applicationDbContext.Products.Any())
            {
                var categories = applicationDbContext.Category.ToList();
                var products = new List<Product>
                {
                    new() { Title = "Atomic Habits", Author = "James Clear", Description = "Build good habits and break bad ones.", Price = 22.5m, CategoryId = categories.First(c => c.CategoryName == "Self-Help").Id },
                    new() { Title = "Sapiens", Author = "Yuval Noah Harari", Description = "A brief history of humankind.", Price = 18.9m, CategoryId = categories.First(c => c.CategoryName == "History").Id },
                    new() { Title = "Clean Code", Author = "Robert C. Martin", Description = "A Handbook of Agile Software Craftsmanship.", Price = 32.0m, CategoryId = categories.First(c => c.CategoryName == "Technology").Id },
                    new() { Title = "Steve Jobs", Author = "Walter Isaacson", Description = "Biography of Steve Jobs.", Price = 25.0m, CategoryId = categories.First(c => c.CategoryName == "Biography").Id },
                    new() { Title = "The Subtle Art of Not Giving a F*ck", Author = "Mark Manson", Description = "Counterintuitive self-help guide.", Price = 19.5m, CategoryId = categories.First(c => c.CategoryName == "Self-Help").Id },
                    new() { Title = "1984", Author = "George Orwell", Description = "Dystopian novel about totalitarianism.", Price = 14.9m, CategoryId = categories.First(c => c.CategoryName == "Fiction").Id },
                    new() { Title = "Brief Answers to the Big Questions", Author = "Stephen Hawking", Description = "Hawking's thoughts on the universe.", Price = 21.0m, CategoryId = categories.First(c => c.CategoryName == "Science").Id },
                    new() { Title = "Thinking, Fast and Slow", Author = "Daniel Kahneman", Description = "Explores how we think and decide.", Price = 24.5m, CategoryId = categories.First(c => c.CategoryName == "Philosophy").Id },
                    new() { Title = "Start with Why", Author = "Simon Sinek", Description = "How great leaders inspire action.", Price = 20.0m, CategoryId = categories.First(c => c.CategoryName == "Business").Id },
                    new() { Title = "The Art of War", Author = "Sun Tzu", Description = "Ancient military treatise.", Price = 11.9m, CategoryId = categories.First(c => c.CategoryName == "History").Id },
                    new() { Title = "The Lean Startup", Author = "Eric Ries", Description = "Entrepreneurship principles.", Price = 23.0m, CategoryId = categories.First(c => c.CategoryName == "Business").Id },
                    new() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Description = "Classic American novel.", Price = 15.0m, CategoryId = categories.First(c => c.CategoryName == "Fiction").Id },
                    new() { Title = "Can’t Hurt Me", Author = "David Goggins", Description = "Master your mind and defy the odds.", Price = 21.5m, CategoryId = categories.First(c => c.CategoryName == "Health & Fitness").Id },
                    new() { Title = "Art: A Visual History", Author = "Robert Cumming", Description = "From cave paintings to modern art.", Price = 30.0m, CategoryId = categories.First(c => c.CategoryName == "Art & Design").Id },
                    new() { Title = "The Selfish Gene", Author = "Richard Dawkins", Description = "Evolutionary biology explained.", Price = 19.0m, CategoryId = categories.First(c => c.CategoryName == "Science").Id },
                };
                applicationDbContext.Products.AddRange(products);
                await applicationDbContext.SaveChangesAsync();
            }




        }

        public async static Task ApplyPendingMigraiton(this WebApplication webaApp, ApplicationDbContext applicationDbContext)
        {
            var pendingMigrations = applicationDbContext.Database.GetPendingMigrations();
            if (pendingMigrations.Any())
            {
                await applicationDbContext.Database.MigrateAsync();
            }

        }
    }
}
