using Microsoft.AspNetCore.Components.Web;


namespace Tabloid.Models.DTOs;

public class PostDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? HeaderImage { get; set; }

    public string Content { get; set; }
    public int CategoryId { get; set; }
    public DateTime? PublicationDate { get; set; }
    public int AuthorUserId { get; set; }
    public bool? Approved { get; set; }
}