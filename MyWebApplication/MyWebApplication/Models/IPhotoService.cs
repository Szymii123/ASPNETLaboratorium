using Data.Entities;

namespace MyWebApplication.Models;

public interface IPhotoService
{
    int AddPhoto(Photo photo);
    bool DeletePhotoById(int id);
    bool UpdatePhoto(Photo photo);
    List<Photo> GetPhotos();
    Photo? GetPhotoById(int id);
    List<AuthorEntity> GetAllAuthors();
}