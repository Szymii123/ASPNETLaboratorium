using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace MyWebApplication.Models;

public class Author
{
    [Display(Name ="Autor")]
    public string FullName { get; set; }
}