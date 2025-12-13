namespace MyWebApplication.Models;

public class PagedPhotos
{
    public List<Photo>  Photos  { get; set; }
    public int CurrentPage { get; set; }
    public int TotalItems  { get; set; }
    public int TotalPages { get; set; }
}