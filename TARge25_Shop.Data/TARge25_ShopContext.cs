using Microsoft.EntityFrameworkCore;
using TARge25_Shop.Core.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TARge25_Shop.Core.Domain.Library;


namespace TARge25_Shop.Data
{
    // Nimetasime classi TARge25_ShopContext, mis pärib DBContext klassi
    public class TARge25_ShopContext : IdentityDbContext<ApplicationUser>
    {
        // Tegime konteksti, mis pärib DBContext klassi
        public TARge25_ShopContext(DbContextOptions<TARge25_ShopContext> options)
            : base(options) { } // consturctor


        // vaja lisada dbSet, mis on seotud meie domain klassiga Spaceship
        public DbSet<Spaceship> Spaceships { get; set; }

        public DbSet<FileToApi> FileToApis { get; set; }

        public DbSet<RealEstate> RealEstates { get; set; }

        public DbSet<FileToDatabase> FileToDatabases { get; set; }

        // Kindergarten dbSet
        public DbSet<Kindergarten> Kindergartens { get; set; }

        // Library dbSet
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book ja Loan seos (1 : mitu)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            // Reader ja Loan seos (1 : mitu)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Reader)
                .WithMany(r => r.Loans)
                .HasForeignKey(l => l.ReaderId);
        }

        // Andmebaasi ühendus on seadistatud appsettings.json failis.
        // Program.cs loeb ConnectionStrings sektsioonist DefaultConnection väärtuse.
        // TARge25_ShopContext.cs failis on registreeritud andmebaasi loomine
        // DbContext asemel on kasutusel IdentityDbContext<ApplicationUser>
        // Kuna varasemalt on rakendusele lisatud Kasutaja sisselogimine
    }
}
