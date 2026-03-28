using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ConfectioneryManager.Models
{
    public class ConfectioneryContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ReleaseDate> ReleaseDates { get; set; }
        public DbSet<ReleaseLine> ReleaseLines { get; set; }

        public ConfectioneryContext()
        {
            if (!File.Exists("app.db"))
            {
                Database.EnsureCreated();
                SeedData();
            }
        }

        public ConfectioneryContext(DbContextOptions<ConfectioneryContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                string connectionString = configuration.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlite(connectionString);
            }
        }

        private void SeedData()
        {
            if (!Ingredients.Any())
            {
                Ingredients.AddRange(
                    new Ingredient { ingredient = "Мука", price = 30 },
                    new Ingredient { ingredient = "Яйца", price = 50 },
                    new Ingredient { ingredient = "Молоко", price = 100 }
                );
                SaveChanges();
            }

            if (!Products.Any())
            {
                Products.AddRange(
                    new Product { product = "Наполеон", price = 900 },
                    new Product { product = "Прага", price = 1500 },
                    new Product { product = "Муравейник", price = 1000 }
                );
                SaveChanges();
            }

            if (!Recipes.Any())
            {
                Recipes.AddRange(
                    new Recipe { id_product = 1, id_ingredient = 1, number = 1, quantity = 400 },
                    new Recipe { id_product = 1, id_ingredient = 2, number = 2, quantity = 50 },
                    new Recipe { id_product = 1, id_ingredient = 3, number = 3, quantity = 50 }
                );
                SaveChanges();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().ToTable("products_reference");
            modelBuilder.Entity<Ingredient>().ToTable("ingredients_reference");
            modelBuilder.Entity<ReleaseDate>().ToTable("release_date");
            modelBuilder.Entity<ReleaseLine>().ToTable("release_lines");
            modelBuilder.Entity<Recipe>().ToTable("recipe");

            modelBuilder.Entity<Product>()
                .HasKey(p => p.id_product);

            modelBuilder.Entity<Ingredient>()
                .HasKey(i => i.id_ingredient);

            modelBuilder.Entity<ReleaseDate>()
                .HasKey(rd => rd.id_release);

            modelBuilder.Entity<ReleaseLine>()
                .HasKey(rl => new { rl.id_release, rl.id_product });

            modelBuilder.Entity<Recipe>()
                .HasKey(r => new { r.id_product, r.id_ingredient });

            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Recipes)
                .HasForeignKey(r => r.id_product)
                .HasPrincipalKey(p => p.id_product);

            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Ingredient)
                .WithMany(i => i.Recipes)
                .HasForeignKey(r => r.id_ingredient)
                .HasPrincipalKey(i => i.id_ingredient);
        }
    }
}