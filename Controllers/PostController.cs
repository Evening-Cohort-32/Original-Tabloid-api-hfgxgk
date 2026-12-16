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
public class PostController : ControllerBase
{
    private TabloidDbContext _dbContext;

    public PostController(TabloidDbContext context)
    {
        _dbContext = context;
    }

    [HttpGet]
    public IActionResult GetAllPosts()
    {
        return Ok(_dbContext.Posts
        .Include(p => p.AuthorUser)
        .Where(p => p.Approved == true)
        .Where(p => p.PublicationDate < DateTime.Now)
        .OrderByDescending(p => p.PublicationDate)
        .ToList());
    }

    [HttpGet("{id}")]
    // [Authorize]
    public IActionResult GetPostById(int id)
    {
        Post postToReturn = _dbContext.Posts
        .Include(p => p.AuthorUser)
            .ThenInclude(au => au.IdentityUser)
        .Include(p => p.Category)
        .Include(p => p.Tags)
        .SingleOrDefault(p => p.Id == id);

        if (postToReturn == null)
        {
            return NotFound();
        }

        return Ok(new Post
        {
            Id = postToReturn.Id,
            Title = postToReturn.Title,
            HeaderImage = postToReturn.HeaderImage,
            Content = postToReturn.Content,
            CategoryId = postToReturn.CategoryId,
            Category = postToReturn.Category,
            Tags = postToReturn.Tags,
            PublicationDate = postToReturn.PublicationDate,
            AuthorUserId = postToReturn.AuthorUserId,
            AuthorUser = new UserProfile
            {
                Id = postToReturn.AuthorUser.Id,
                FirstName = postToReturn.AuthorUser.FirstName,
                LastName = postToReturn.AuthorUser.LastName,
                CreateDateTime = postToReturn.AuthorUser.CreateDateTime,
                ImageLocation = postToReturn.AuthorUser.ImageLocation,
                IdentityUserId = postToReturn.AuthorUser.IdentityUserId,
                UserName = postToReturn.AuthorUser.IdentityUser.UserName
            },
            Approved = postToReturn.Approved
        });
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public IActionResult ApprovePost(int id)
    {
        Post post = _dbContext.Posts.SingleOrDefault(p => p.Id == id);
        if (post == null)
        {
            return NotFound();
        }
        post.Approved = true;
        _dbContext.SaveChanges();
        return NoContent();
    }

    [HttpPut("{id}/unapprove")]
    [Authorize(Roles = "Admin")]
    public IActionResult UnapprovePost(int id)
    {
        Post post = _dbContext.Posts.SingleOrDefault(p => p.Id == id);
        if (post == null)
        {
            return NotFound();
        }
        post.Approved = false;
        _dbContext.SaveChanges();
        return NoContent();
    }

    [HttpPost("{id}/tags")]
    public IActionResult AddTags(int id, AddPostTagsRequest request)
    {
        var post = _dbContext.Posts
            .Include(p => p.Tags)
            .SingleOrDefault(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        var requestedTagIds = request.TagIds.Distinct().ToList();
        var tags = _dbContext.Tags
            .Where(tag => requestedTagIds.Contains(tag.Id))
            .ToList();

        if (tags.Count != requestedTagIds.Count)
        {
            return BadRequest("All tag IDs must exist.");
        }

        var associatedTagIds = post.Tags.Select(tag => tag.Id).ToHashSet();
        foreach (var tag in tags.Where(tag => !associatedTagIds.Contains(tag.Id)))
        {
            post.Tags.Add(tag);
        }

        _dbContext.SaveChanges();

        return Ok(post.Tags
            .Select(tag => new TagResponse(tag.Id, tag.Name))
            .ToList());
    }

    [HttpDelete("{id}/tags")]
    public IActionResult RemoveTags(int id, RemovePostTagsRequest request)
    {
        var post = _dbContext.Posts
            .Include(p => p.Tags)
            .SingleOrDefault(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        var tagsToRemove = post.Tags
            .Where(tag => request.TagIds.Contains(tag.Id))
            .ToList();

        foreach (var tag in tagsToRemove)
        {
            post.Tags.Remove(tag);
        }

        _dbContext.SaveChanges();

        return NoContent();
    }


    [HttpPost]
    [Authorize]
    public IActionResult CreatePost(Post post)
    {
        if (post.CategoryId == 0)
        {
            return BadRequest(new Dictionary<string, string[]>
            {
                {"Category",new[] {"Category is required."}}
            });
        }

        string identityUserId = User.FindFirstValue
        (ClaimTypes.NameIdentifier);
        UserProfile initiatingUser = _dbContext.
        UserProfiles.SingleOrDefault(up => up.IdentityUserId == identityUserId);

        post.PublicationDate = DateTime.Now;
        post.AuthorUserId = initiatingUser.Id;
        post.Approved = true;

        _dbContext.Posts.Add(post);
        _dbContext.SaveChanges();
        return Created($"/api/post/{post.Id}", post);
    }


    [HttpPut("{id}")]
    [Authorize]
    public IActionResult EditPost(int id, Post post)
    {
        Post postToEdit = _dbContext.Posts.SingleOrDefault(p => p.Id == id);
        if (postToEdit == null)
        {
            return NotFound();
        }

        postToEdit.Title = post.Title;
        postToEdit.Content = post.Content;
        postToEdit.Category = post.Category;
        postToEdit.HeaderImage = post.HeaderImage;
        postToEdit.PublicationDate = post.PublicationDate;

        _dbContext.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult DeletePost(int id)
    {
        Post postToDelete = _dbContext.Posts.SingleOrDefault(p => p.Id == id);
        if (postToDelete == null)
        {
            return NotFound();
        }

        _dbContext.Remove(postToDelete);
        _dbContext.SaveChanges();
        return NoContent();
    }
}