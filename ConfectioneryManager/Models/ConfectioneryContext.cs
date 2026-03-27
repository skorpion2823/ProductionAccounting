using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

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
        }
        public ConfectioneryContext(DbContextOptions<ConfectioneryContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    var configuration = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .Build();

                    string connectionString = configuration.GetConnectionString("DefaultConnection");

                    optionsBuilder.UseMySql(
                        connectionString,
                        ServerVersion.AutoDetect(connectionString),
                        options => options.EnableRetryOnFailure(
                            maxRetryCount: 3,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null
                        )
                    );
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка при загрузке настроек подключения: {ex.Message}");
                }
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