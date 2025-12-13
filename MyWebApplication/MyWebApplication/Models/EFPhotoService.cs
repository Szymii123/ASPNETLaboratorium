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

    public List<Photo> GetPhotos()
    {
        return _context.Photos.Include(e => e.Author).Select(e => PhotoMapper.FromEntity(e)).ToList(); ;
    }

    public Photo? GetPhotoById(int id)
    {
        return PhotoMapper.FromEntity(_context.Photos.Include(e => e.Author).FirstOrDefault(e => e.Id == id));
    }

    public List<AuthorEntity> GetAllAuthors()
    {
        return _context.Authors.ToList();
    }
}