using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class AppDbContext : DbContext
{
    public DbSet<PhotoEntity> Photos { get; set; }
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
        modelBuilder.Entity<PhotoEntity>().HasData(
            new PhotoEntity()
            {
                Id = 1,
                Data = new DateTime(2025, 11,1),
                Hour = new TimeOnly(12,59),
                Author = "Autor1",
                Camera = "Camera1",
                Description = "Some description1",
                Resolution = "1920x1080",
                Format = "png",
                Priority = Priority.High,
                Created = new DateTime(2025, 11,10)
            },
            new PhotoEntity()
            {
                Id = 2,
                Data = new DateTime(2025, 5,12),
                Hour = new TimeOnly(4,30),
                Author = "Autor2",
                Camera = "Camera2",
                Description = "Some description2",
                Resolution = "1280x1024",
                Format = "jpg",
                Priority = Priority.Low,
                Created = new DateTime(2025, 5,27)
            }
        );
    }
}