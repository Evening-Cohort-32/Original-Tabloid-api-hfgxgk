using System.ComponentModel.DataAnnotations;

namespace Tabloid.Models.DTOs;

public class RemovePostTagsRequest
{
    [Required]
    [MinLength(1)]
    public List<int> TagIds { get; init; } = new();
}