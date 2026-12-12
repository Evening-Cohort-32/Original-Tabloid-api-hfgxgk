using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.SignalR;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tabloid.Models;

public class Post
{
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }
    public string? HeaderImage { get; set; }
    [Required]
    public string Content { get; set; }
    [Required]
    [ForeignKey("CategoryId")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public DateTime? PublicationDate { get; set; }
    [Required]
    public int AuthorUserId { get; set; }
    public UserProfile AuthorUser { get; set; }
    public bool? Approved { get; set; }
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}