using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;
[Table("Authors")]
public class AuthorEntity
{
    public int Id { get; set; }
    [MaxLength(20)]
    [MinLength(2)]
    [Required]
    public string Name { get; set; }
    [MaxLength(20)]
    [MinLength(2)]
    [Required]
    public string Surname { get; set; }
    [Required]
    public int Age { get; set; }
    public Address Address { get; set; }
    public ISet<PhotoEntity> Photos { get; set; }
}