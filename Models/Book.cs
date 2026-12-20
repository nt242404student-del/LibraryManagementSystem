using System.ComponentModel.DataAnnotations;

namespace MenaxhimiBibliotekes.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(200, ErrorMessage = "The title cannot exceed 200 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter an author.")]
    [StringLength(120, ErrorMessage = "The author name cannot exceed 120 characters.")]
    [Display(Name = "Author")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a category.")]
    [StringLength(80, ErrorMessage = "The category cannot exceed 80 characters.")]
    [Display(Name = "Category")]
    public string Category { get; set; } = string.Empty;

    [Range(1450, 9999, ErrorMessage = "Enter a valid publication year (1450–9999).")]
    [Display(Name = "Publication year")]
    public int PublicationYear { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Please enter an ISBN.")]
    [RegularExpression(@"^(?:\d{9}[\dXx]|\d{13})$", ErrorMessage = "Enter a valid 10- or 13-character ISBN without spaces or hyphens.")]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Display(Name = "Available for checkout")]
    public bool IsAvailable { get; set; } = true;
}
