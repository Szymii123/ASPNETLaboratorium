using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyWebApplication.Models;

namespace MyWebApplication.Controllers;

public class PhotoController : Controller
{
    private readonly IPhotoService _photoService;
    public PhotoController(IPhotoService photoService)
    {
        _photoService = photoService;
    }

    public IActionResult Index([FromQuery] int page)
    {
        if(page < 1)
            RedirectToAction("Index", new {Page=1});
        
        return View(_photoService.GetPhotos(page));
    }

    private List<SelectListItem> GetSelectListItem()
    {
        return _photoService
            .GetAllAuthors()
            .Select(a => new SelectListItem(){Value = a.Id.ToString(), Text = $"{a.Name} {a.Surname}"})
            .ToList();
    }
    
    [HttpGet]
    public IActionResult Create(){
        Photo photo = new Photo();
        photo.Authors = GetSelectListItem();
        return View(photo);
    }

    [HttpPost]
    public IActionResult Create([FromForm] Photo photo)
    {
        if (ModelState.IsValid)
        {
           _photoService.AddPhoto(photo);
            return RedirectToAction("Index", new {Page=1});
        } else {
            photo.Authors = GetSelectListItem();
            return View(photo); 
        }
    }
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        Photo photo = _photoService.GetPhotoById(id);
        if (photo == null)
            return NotFound();

        return View(photo);
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        Photo photo = _photoService.GetPhotoById(id);
        if (photo == null)
            return NotFound();

        photo.Authors = GetSelectListItem();

        return View(photo);
    }
    
    [HttpPost]
    public IActionResult Edit(int id, Photo model)
    {
        ModelState.Remove(nameof(Photo.Id));
        
        if (ModelState.IsValid)
        {
            bool result = _photoService.UpdatePhoto(model);
            if(result)
                return RedirectToAction("Index", new {Page=1});

            return NotFound();
        }

        model.Authors = GetSelectListItem();

        return View(model);
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        Photo photo = _photoService.GetPhotoById(id);
        if (photo == null)
            return NotFound();

        return View(photo);
    }
  
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        bool result = _photoService.DeletePhotoById(id);
        if(result)
         return RedirectToAction("Index");
            
        return NotFound();
    }
}