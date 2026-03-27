using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ConfectioneryManager.Models
{
    public class ConfectioneryContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ReleaseDate> ReleaseDates { get; set; }
        public DbSet<ReleaseLine> ReleaseLines { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString =
                "server=localhost;" +
                "port=3306;" +
                "database=confectionery;" +
                "user=root;" +
                "password=112116;" +
                "charset=utf8mb4;" +
                "SslMode=None";

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );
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

            // ВАЖНО: Настраиваем связи для Recipe
            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Recipes) // Если есть свойство Recipes в Product
                .HasForeignKey(r => r.id_product)
                .HasPrincipalKey(p => p.id_product);

            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Ingredient)
                .WithMany(i => i.Recipes) // Если есть свойство Recipes в Ingredient
                .HasForeignKey(r => r.id_ingredient)
                .HasPrincipalKey(i => i.id_ingredient);
        }
    }
}