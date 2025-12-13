using Data.Entities;
using MyWebApplication.Models;

namespace MyWebApplication.Mappers;

public class PhotoMapper
{
    public static Photo FromEntity(PhotoEntity entity)
    {
        return new Photo()
        {
            Id = entity.Id,
            Data = entity.Data,
            Hour = entity.Hour,
            Description = entity.Description,
            Camera = entity.Camera,
            Author = entity.Author,
            Resolution = entity.Resolution,
            Format = entity.Format,
            Priority = entity.Priority,
            Created = entity.Created,
        };
    }
    
    public static PhotoEntity ToEntity(Photo photo)
    {
        return new PhotoEntity()
        {
            Id = photo.Id,
            Data = photo.Data,
            Hour = photo.Hour,
            Description = photo.Description,
            Camera = photo.Camera,
            Author = photo.Author,
            Resolution = photo.Resolution,
            Format = photo.Format,
            Priority = photo.Priority,
            Created = photo.Created,
        };
    }
}