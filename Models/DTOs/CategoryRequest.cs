using System.ComponentModel.DataAnnotations;

namespace Tabloid.Models.DTOs;


public class CategoryRequest
{
    [Required]
    [StringLength(50)]
    public string Name { get; init; } = string.Empty;
}
