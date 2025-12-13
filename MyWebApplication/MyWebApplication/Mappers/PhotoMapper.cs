using Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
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
            AuthorId = entity.AuthorId,
            Resolution = entity.Resolution,
            Format = entity.Format,
            Priority = entity.Priority,
            Created = entity.Created,
            Author = new Author(){FullName = $"{entity.Author.Name} {entity.Author.Surname}"},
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
            AuthorId = photo.AuthorId,
            Resolution = photo.Resolution,
            Format = photo.Format,
            Priority = photo.Priority,
            Created = photo.Created,
        };
    }
}