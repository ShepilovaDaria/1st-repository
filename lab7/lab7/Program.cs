using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace lab7
{
    [Table("categories")]
    public class Category
    {
        [Column("id")] //первичный ключ
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set;} = string.Empty;
        public List<Product> Products { get; set; } = new();
    }

    [Table("products")]
    public class Product
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("price")]
        public decimal Price {get; set;}

        [Column("category_id")]
        public int CategoryId { get; set; }
        public Category? Category { get; set;}
    }
    public class AppDBcontext : DbContext
    {

        public DbSet<Category> Categories { get; set;}
        public DbSet<Product> Products { get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=mydb;Username=userr;Password=meW");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            using var db = new AppDBcontext();
            db.Database.EnsureCreated();


            Console.WriteLine(" Создание категорий и продуктов ");
            var sportc = new Category {Name = " Спорт" };
            var clothc = new Category { Name = "Одежда" };
            var s1 = new Product {Name = "Гантели", Price = 1599m, Category =sportc };
            var s2 = new Product {Name = "Спортивная сумка", Price = 1088m, Category = sportc};
            
            db.Categories.AddRange(sportc,clothc);

            db.Products.AddRange(s1, s2);
            db.SaveChanges();

            Console.WriteLine("Добавлены данные \n");



            Console.WriteLine(" Чтение продуктов по их категориям.");
            var categories = db.Categories.Include(c =>c.Products).ToList();
            foreach (var c in categories)
            {

                Console.WriteLine($"Категория: {c.Name}");
                foreach (var p in c.Products)
                {
                    Console.WriteLine($"{p.Name} ({p.Price} руб )");
                }
            }
            Console.WriteLine();


            Console.WriteLine("Обновление категории продукта");
            var updatep = db.Products.FirstOrDefault(p =>p.Name == "Спортивная сумка");

            if (updatep != null)
            {
                updatep.Category =clothc;

                db.SaveChanges();
                Console.WriteLine($"Продукт '{updatep.Name}' перемещён в категорию '{clothc.Name}'.\n");
            }

            Console.WriteLine("Удаление категории и всех связанных продуктов");
            var deleteC = db.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Name == " Спорт");

            if (deleteC != null)
            {
                db.Categories.Remove(deleteC);
                db.SaveChanges();

                Console.WriteLine($"Категория '{deleteC.Name}' и все её товары удалены.");
            }
        }

    }
}
