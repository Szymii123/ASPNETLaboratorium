using Data;
using Data.Entities;

namespace MyWebApplication.Models;

public class MemoryPhotoService : IPhotoService
{
    private readonly IDateTimeProvider _timeProvider;
    private Dictionary<int, Photo> _items = new Dictionary<int, Photo>();
    private int id = 0;

    public MemoryPhotoService(IDateTimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public int AddPhoto(Photo photo)
    {
        photo.Created = _timeProvider.GetCurrent();
        photo.Id = ++id;
        _items.Add(photo.Id, photo);
        return photo.Id;
    }

    public bool DeletePhotoById(int id)
    {
        if (_items.ContainsKey(id)){
            _items.Remove(id);
            return true;
        } else {
            return false;
        }
    }

    public bool UpdatePhoto(Photo photo)
    {
        if (_items.ContainsKey(photo.Id)){
            _items[id] = photo;
            return true;
        } else {
            return false;
        }
    }

    public PagedPhotos GetPhotos(int page = 1)
    {
        var photos =  _items.Values.ToList();
        var totalPhotos = photos.Count;
        var totalPages =  (int)Math.Ceiling(totalPhotos / 10.0);

        return new PagedPhotos()
        {
            TotalPages = totalPages,
            TotalItems = totalPhotos,
            Photos = photos,
            CurrentPage = page
        };
    }

    public Photo? GetPhotoById(int id)
    {
        if (_items.ContainsKey(id)){
            return _items[id];
        } else {
            return null;
        }
    }

    public List<AuthorEntity> GetAllAuthors()
    {
        return new List<AuthorEntity>()
            {
                new AuthorEntity()
                {
                    Id = 1,
                    Name = "name1",
                    Surname = "surname1",
                    Photos = new HashSet<PhotoEntity>(),
                    Age = 30,
                    Address = new Address()
                    {
                        City = "city",
                        Street = "street",
                        PostalCode = "postalcode",
                        Region = "region",
                    }
                    
                }
                
            };
    }
}