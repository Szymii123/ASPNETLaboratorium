using System.ComponentModel.DataAnnotations;
using Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyWebApplication.Models;

public class Photo
{
    [HiddenInput]
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj datę wykonania zdjęcia")]
    [DataType(DataType.Date)]
    [Display(Name = "Data wykonania")]
    public DateTime Data { get; set; }

    [Required(ErrorMessage = "Podaj godzinę wykonania zdjęcia")]
    [DataType(DataType.Time)]
    [Display(Name = "Godzina wykonania")]
    public TimeOnly Hour { get; set; }

    [Required(ErrorMessage = "Podaj opis zdjęcia")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Opis musi mieć od 2 do 500 znaków")]
    [Display(Name = "Opis")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Podaj użyty aparat / kamerę")]
    [Display(Name = "Aparat / Kamera")]
    public string Camera { get; set; }

    [Required(ErrorMessage = "Podaj rozdzielczość, np. 1920x1080")]
    [RegularExpression(@"^\d{3,5}x\d{3,5}$", ErrorMessage = "Podaj rozdzielczość w formacie np. 1920x1080")]
    [Display(Name = "Rozdzielczość")]
    public string Resolution { get; set; }

    [Required(ErrorMessage = "Podaj format pliku (np. jpg, png)")]
    [RegularExpression(@"^(jpg|jpeg|png|gif|bmp|tiff|webp)$", ErrorMessage = "Dopuszczalne formaty: jpg, jpeg, png, gif, bmp, tiff, webp")]
    [Display(Name = "Format")]
    public string Format { get; set; }
    [Display(Name = "Priorytet")]
    public Priority Priority { get; set; }
    [ValidateNever]
    public Author Author {get; set;}
    [HiddenInput]
    public DateTime Created  { get; set; }
    [HiddenInput]
    public int AuthorId { get; set; }
    [ValidateNever]
    public List<SelectListItem> Authors { get; set; }
}