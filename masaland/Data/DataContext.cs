using MasaLand.Models;
using Microsoft.EntityFrameworkCore;

namespace MasaLand.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Emplooyer> Emplooyers { get; set; }
        public DbSet<FavoriProduct> FavoriProducts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                    new List<Product> 
                    {
                        new Product {ProductId =2, Name = "Order 1", Description = "Description 1", Price = 10.0,CategoryId =1, EmplooyerId=1,
                            ImageUrl="ata/png",HomePage=true,FavoriProduct=true,BestSellers=true }
                    }


                );


            modelBuilder.Entity<FavoriProduct>().HasData(
                    new List<FavoriProduct>
                    {
                        new FavoriProduct {Id =2, Name = "Order 1", Description = "Description 1", Price = 10.0,CategoryId =1, 
                            ImageUrl="ata/png"}
                    }


                );

            modelBuilder.Entity<Slider>().HasData(
                   new List<Slider>
                   {
                        
                   }


               );

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.ProductId); // ProductId'nin PK olduğunu belirt
                entity.Property(p => p.ProductId).HasColumnName("Id"); // ProductId'yi DB'deki "Id" sütununa eşle

                // Product'ın CategoryId FK'sının Category tablosundaki "Id" (PK) sütununa işaret ettiğini belirt
                // Bu genellikle EF Core tarafından otomatik algılanır ama emin olmak için eklenebilir:
                // entity.HasOne(p => p.Category)
                //       .WithMany(c => c.Products) // Category sınıfında Products listesi varsa
                //       .HasForeignKey(p => p.CategoryId)
                //       .HasPrincipalKey(c => c.Id); // Eğer Category PK'sı C#da Id ise, ya da CategoryId ise ve Id'ye mapleniyorsa
            });

            modelBuilder.Entity<Category>().HasData(
                   new List<Category>
                   {
                        new Category {CategoryId =1, CategoryName = "Masa", Url = "Harika 1" },
                   }


               );

            modelBuilder.Entity<Emplooyer>().HasData(
                  new List<Emplooyer>
                  {
                        new Emplooyer {EmplooyerId =1, FullName = "Ali Kılıç", ComponyName = "Kılıç Yapı",Adress ="Bursa", },
                  }


              );

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products"); // Product entity'sinin "Products" tablosuna eşlendiğinden emin olun
                                            // ... Product için diğer yapılandırmalar ...
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");   // Order entity'sinin "Orders" tablosuna eşlendiğinden emin olun
                                            // ... Order için diğer yapılandırmalar ...
            });

            modelBuilder.Entity<Emplooyer>(entity =>
            {
                entity.ToTable("Emplooyer");   // Order entity'sinin "Orders" tablosuna eşlendiğinden emin olun
                                            // ... Order için diğer yapılandırmalar ...
            });

        }

       

        // Define your DbSet properties for your entities here
        // public DbSet<YourEntity> YourEntities { get; set; }
    }
}
