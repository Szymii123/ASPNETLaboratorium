using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class AppDbContext : DbContext
{
    public DbSet<PhotoEntity> Photos { get; set; }
    public DbSet<AuthorEntity> Authors { get; set; }
    private string DbPath { get; set; }

    public AppDbContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData; 
        var path = Environment.GetFolderPath(folder); 
        DbPath = System.IO.Path.Join(path, "photos.db"); 
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={DbPath}");
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<PhotoEntity>()
            .HasOne(x =>  x.Author)
            .WithMany(x => x.Photos)
            .HasForeignKey(x => x.AuthorId);
        modelBuilder.Entity<PhotoEntity>()
            .Property(e => e.AuthorId)
            .HasDefaultValue(101); 
        
        modelBuilder.Entity<PhotoEntity>().HasData(
            new PhotoEntity()
            {
                Id = 1,
                Data = new DateTime(2025, 11,1),
                Hour = new TimeOnly(12,59),
                Camera = "Sony",
                Description = "Kamera Sony",
                Resolution = "1920x1080",
                Format = "png",
                Priority = Priority.High,
                Created = new DateTime(2025, 11,10),
                AuthorId = 101
            },
            new PhotoEntity()
            {
                Id = 2,
                Data = new DateTime(2025, 5,12),
                Hour = new TimeOnly(4,30),
                Camera = "Samsung",
                Description = "Kamera Samsung",
                Resolution = "1280x1024",
                Format = "jpg",
                Priority = Priority.Low,
                Created = new DateTime(2025, 5,27),
                AuthorId = 102 
            }
        );
        
        modelBuilder.Entity<AuthorEntity>()
            .HasData(
                new AuthorEntity { Id = 101, Name = "Jan", Surname = "Kowalski", Age = 35 },
                new AuthorEntity { Id = 102, Name = "Krzysztof", Surname = "Nowak", Age = 50 }
            );

        modelBuilder.Entity<AuthorEntity>()
            .OwnsOne(a => a.Address)
            .HasData(
                new { AuthorEntityId = 101, City = "Kraków", Street = "Św. Filipa 17", PostalCode = "31-150", Region = "małopolskie" },
                new { AuthorEntityId = 102, City = "Kraków", Street = "Krowoderska 45/6", PostalCode = "31-150", Region = "małopolskie" }
            );

       
    }
}