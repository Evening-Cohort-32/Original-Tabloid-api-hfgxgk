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
using Microsoft.EntityFrameworkCore;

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
        string identityUserId = User.FindFirstValue
        (ClaimTypes.NameIdentifier);
        UserProfile initiatingEmployee = _dbContext.
        UserProfiles.SingleOrDefault(up => up.IdentityUserId == identityUserId);

        comment.AuthorUserId = initiatingEmployee.Id;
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
        return Ok(
            _dbContext.Comments
        .Include(c => c.AuthorUser)
        .ThenInclude(au => au.IdentityUser)
        .Where(c => c.PostId == post.Id)
        .OrderByDescending(c => c.CreationDate)
        .Select(c => new Comment
        {
            Id = c.Id,
            Subject = c.Subject,
            Content = c.Content,
            CreationDate = c.CreationDate,
            PostId = c.PostId,
            AuthorUserId = c.AuthorUserId,
            AuthorUser = new UserProfile
            {
                Id = c.AuthorUser.Id,
                FirstName = c.AuthorUser.FirstName,
                LastName = c.AuthorUser.LastName,
                CreateDateTime = c.AuthorUser.CreateDateTime,
                ImageLocation = c.AuthorUser.ImageLocation,
                IdentityUserId = c.AuthorUser.IdentityUserId,
                UserName = c.AuthorUser.IdentityUser.UserName
            }
        }).ToList()
        );
    }

    [HttpGet("{id}/comment")]
    [Authorize]
    public IActionResult GetCommentById(int id)
    {
        Comment commentToReturn = _dbContext.Comments.SingleOrDefault(c => c.Id == id);
        if (commentToReturn == null)
        {
            return NotFound();
        }

        return Ok(commentToReturn);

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