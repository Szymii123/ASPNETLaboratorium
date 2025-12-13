using System.ComponentModel.DataAnnotations;

namespace MyWebApplication.Models;

public enum Operators
{
    [Display(Name = "Nieznany")]Unknown,
    [Display(Name = "+")]Add,
    [Display(Name = "*")]Mul, 
    [Display(Name = "-")]Sub,
    [Display(Name = "/")]Div
}