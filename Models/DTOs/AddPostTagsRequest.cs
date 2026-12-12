using System.ComponentModel.DataAnnotations;

namespace Tabloid.Models.DTOs;

public class AddPostTagsRequest
{
    [Required]
    [MinLength(1)]
    public List<int> TagIds { get; init; } = new();
}