using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using Tabloid.Models;
using Tabloid.Models.DTOs;
using Tabloid.Data;

namespace Tabloid.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CommentController : ControllerBase
{
    private TabloidDbContext _dbContext;

    public CommentController(TabloidDbContext context)
    {
        _dbContext = context;
    }

    [HttpPost]
    [Authorize]
    public IActionResult CreateComment(Comment comment)
    {
        comment.CreationDate = DateTime.Now;
        _dbContext.Comments.Add(comment);
        _dbContext.SaveChanges();

        return Created($"/api/comments/{comment.Id}", comment);
    }


    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult DeleteComment(int id)
    {
        Comment commentToDelete = _dbContext.Comments.SingleOrDefault(c => c.Id == id);
        if (commentToDelete == null)
        {
            return NotFound();
        }

        _dbContext.Comments.Remove(commentToDelete);
        _dbContext.SaveChanges();
        return NoContent();
    }

    [HttpGet("{id}")]
    [Authorize]
    public IActionResult GetAPostsComments(int id)
    {
        Post post = _dbContext.Posts.SingleOrDefault(p => p.Id == id);
        if (post == null)
        {
            return NotFound();
        }

        return Ok(_dbContext.Comments
        .Where(c => c.PostId == post.Id)
        );
    }

    [HttpPut("{id}")]
    [Authorize]
    public IActionResult EditComment(int id, Comment comment)
    {
        Comment commentToEdit = _dbContext.Comments.SingleOrDefault(c => c.Id == id);
        if (commentToEdit == null)
        {
            return NotFound();
        }

        commentToEdit.Subject = comment.Subject;
        commentToEdit.Content = comment.Content;
        _dbContext.SaveChanges();
        return NoContent();
    }
}