using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models;

namespace MyWebApplication.Controllers;

public class PhotoController : Controller
{
    static Dictionary<int, Photo> _photos = new Dictionary<int, Photo>();
    
    public IActionResult Index()
    {
        return View(_photos);
    }
    
    [HttpGet]
    public IActionResult Create(){
        return View();
    }

    [HttpPost]
    public IActionResult Create([FromForm] Photo photo)
    {
        if (ModelState.IsValid)
        {
            int id = _photos.Keys.Count != 0 ? _photos.Keys.Max() : 0;
            photo.Id = id + 1;
            _photos.Add(photo.Id, photo);

            return RedirectToAction("Index");
        } else {
            return View(photo); 
        }
    }
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        if (_photos.TryGetValue(id, out var photo))
        {
            return View(photo);
        }

        return NotFound();
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
    
        if (_photos.Keys.Contains(id))
        {
            return View(_photos[id]);
        }
        else
        {
            return NotFound();
        };
    }
    
    [HttpPost]
    public IActionResult Edit(int id, Photo model)
    {
        ModelState.Remove(nameof(Photo.Id));

        if (ModelState.IsValid)
        {
            if (_photos.ContainsKey(id))
            {
                model.Id = id;
            
                _photos[id] = model;

                return RedirectToAction("Index");
            }

            return NotFound();
        }

        return View(model);
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (_photos.TryGetValue(id, out var photo))
        {
            return View(photo);
        }

        return NotFound();
    }
  
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_photos.ContainsKey(id))
        {
            _photos.Remove(id);
        }

        return RedirectToAction("Index");
    }
}