using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("Photos")]
public class PhotoEntity
{
    public int Id { get; set; }
    [Required]
    public DateTime Data { get; set; }
    [Required]
    public TimeOnly Hour { get; set; }
    [MaxLength(500)]
    [MinLength(2)]
    [Required]
    public string Description { get; set; }
    [MaxLength(50)]
    [MinLength(2)]
    [Required]
    public string Camera { get; set; }
    [MaxLength(50)]
    [MinLength(2)]
    [Required]
    public string Author { get; set; }

    [Required]
    [RegularExpression(@"^\d{3,5}x\d{3,5}$", ErrorMessage = "Podaj rozdzielczość w formacie np. 1920x1080")]
    public string Resolution { get; set; }
    [Required]
    [MaxLength(10)]
    [MinLength(2)]
    public string Format { get; set; }
    public Priority Priority { get; set; }
    public DateTime Created  { get; set; }
}