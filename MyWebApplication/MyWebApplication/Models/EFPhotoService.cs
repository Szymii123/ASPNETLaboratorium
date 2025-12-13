using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using MyWebApplication.Mappers;

namespace MyWebApplication.Models;

public class EFPhotoService : IPhotoService
{
    private readonly AppDbContext _context;

    public EFPhotoService(AppDbContext context)
    {
        _context = context;
    }

    public int AddPhoto(Photo photo)
    {
        var e = _context.Photos.Add(PhotoMapper.ToEntity(photo));
        _context.SaveChanges();
        return e.Entity.Id;
    }

    public bool DeletePhotoById(int id)
    {
        PhotoEntity? find = _context.Photos.Find(id);
        if ( find != null)
        {
            _context.Photos.Remove(find);
            _context.SaveChanges();
            return true;
        }

        return false;
    }

    public bool UpdatePhoto(Photo photo)
    {
        _context.Photos.Update(PhotoMapper.ToEntity(photo));
        _context.SaveChanges();
        return true;
    }

    public PagedPhotos GetPhotos(int page = 1)
    {
        var totalItems = _context.Photos.Count();
        var totalPages = (int)Math.Ceiling(totalItems / 10.0);
        
        var photos = _context.Photos
            .Include(e => e.Author)
            .Skip((page - 1) * 10)
            .Take(10)
            .Select(e => PhotoMapper.FromEntity(e)).ToList(); 
        
        return new PagedPhotos()
        {
            TotalItems = totalItems,
            TotalPages = totalPages,
            Photos = photos,
            CurrentPage = page,
        };
    }

    public Photo? GetPhotoById(int id)
    {
        return PhotoMapper.FromEntity(_context.Photos
            .Include(e => e.Author)
            .FirstOrDefault(e => e.Id == id));
    }

    public List<AuthorEntity> GetAllAuthors()
    {
        return _context.Authors.ToList();
    }
}