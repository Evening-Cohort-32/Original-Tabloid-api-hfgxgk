using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace Tabloid.Models;

public class Comment
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Subject { get; set; }
    [Required]
    public string Content { get; set; }
    [Required]
    public int AuthorUserId { get; set; }
    public UserProfile AuthorUser { get; set; }
    public DateTime CreationDate { get; set; }
    public int PostId { get; set; }
}