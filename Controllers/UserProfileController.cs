using Tabloid.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Tabloid.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using Tabloid.Models;
using Microsoft.AspNetCore.Identity;

namespace Tabloid.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserProfileController : ControllerBase
{
    private TabloidDbContext _dbContext;

    public UserProfileController(TabloidDbContext context)
    {
        _dbContext = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult GetUserProfiles()
    {
        string AdminId = _dbContext.Roles
        .Where(r => r.Name == "Admin")
        .Select(r => r.Id)
        .SingleOrDefault();

        return Ok(_dbContext.UserProfiles
        .Include(up => up.IdentityUser)
        .OrderBy(up => up.IdentityUser.UserName)
        .Select(up => new UserProfileDTO
        {
            Id = up.Id,
            FirstName = up.FirstName,
            LastName = up.LastName,
            UserName = up.IdentityUser.UserName,
            IdentityUserId = up.IdentityUser.Id,
            IsAdmin = _dbContext.UserRoles.Any(ur => ur.UserId == up.IdentityUserId && ur.RoleId == AdminId),
            IsActive = up.IsActive
        })
        .ToList());
    }


    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetUserById(int id)
    {

        string AdminId = _dbContext.Roles
        .Where(r => r.Name == "Admin")
        .Select(r => r.Id)
        .SingleOrDefault();

        UserProfileDTO userProfileDTO = _dbContext
        .UserProfiles
        .Include(up => up.IdentityUser)
        .Select(up => new UserProfileDTO
        {
            Id = up.Id,
            FirstName = up.FirstName,
            LastName = up.LastName,
            UserName = up.IdentityUser.UserName,
            IdentityUserId = up.IdentityUser.Id,
            Email = up.IdentityUser.Email,
            ImageLocation = up.ImageLocation,
            CreateDateTime = up.CreateDateTime,
            IsAdmin = _dbContext.UserRoles.Any(ur => ur.UserId == up.IdentityUserId && ur.RoleId == AdminId),
            IsActive = up.IsActive


        })
        .SingleOrDefault(up => up.Id == id);

        if (userProfileDTO == null)
        {
            return BadRequest("Valid user id required.");
        }

        return Ok(userProfileDTO);

    }

    [HttpPut("{id}/Deactivate")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeactivateUserProfile(int id)
    {
        UserProfile userProfileToUpdate = _dbContext
        .UserProfiles
        .SingleOrDefault(up => up.Id == id);

        if (userProfileToUpdate == null)
        {
            return NotFound();
        }

        userProfileToUpdate.IsActive = false;

        _dbContext.SaveChanges();

        return NoContent();
    }

    [HttpPut("{id}/Reactivate")]
    [Authorize(Roles = "Admin")]
    public IActionResult ReactivateUserProfile(int id)
    {
        UserProfile userProfileToUpdate = _dbContext
        .UserProfiles
        .SingleOrDefault(up => up.Id == id);

        if (userProfileToUpdate == null)
        {
            return NotFound();
        }

        userProfileToUpdate.IsActive = true;

        _dbContext.SaveChanges();

        return NoContent();
    }

    [HttpPut("{id}/ChangeToAdmin")]
    [Authorize(Roles = "Admin")]
    public IActionResult ChangeToAdmin(int id)
    {
        string AdminId = _dbContext.Roles
        .Where(r => r.Name == "Admin")
        .Select(r => r.Id)
        .SingleOrDefault();

        string identityUserId = _dbContext
        .UserProfiles
        .Where(up => up.Id == id)
        .Select(up => up.IdentityUser.Id)
        .SingleOrDefault();

        bool IsAdmin = _dbContext.UserRoles.Any(ur => ur.UserId == identityUserId && ur.RoleId == AdminId);

        if (IsAdmin)
        {
            return BadRequest("User is already an admin.");
        }

        else
        {
            _dbContext.UserRoles.Add(new IdentityUserRole<string>
            {
                UserId = identityUserId,
                RoleId = AdminId
            });
            _dbContext.SaveChanges();

            return Ok("User promoted to admin.");
        }


    }

    [HttpPut("{id}/ChangeToAuthor")]
    [Authorize(Roles = "Admin")]
    public IActionResult ChangeToAuthor(int id)
    {
        string AdminId = _dbContext.Roles
        .Where(r => r.Name == "Admin")
        .Select(r => r.Id)
        .SingleOrDefault();

        string identityUserId = _dbContext
        .UserProfiles
        .Where(up => up.Id == id)
        .Select(up => up.IdentityUser.Id)
        .SingleOrDefault();

        bool IsAdmin = _dbContext.UserRoles.Any(ur => ur.UserId == identityUserId && ur.RoleId == AdminId);

        IdentityUserRole<string> userRoleEntry = _dbContext.UserRoles
        .SingleOrDefault(ur => ur.UserId == identityUserId);

        if (IsAdmin)
        {
            _dbContext.UserRoles.Remove(userRoleEntry);
            _dbContext.SaveChanges();

            return Ok();
        }

        else
        {
            return BadRequest("User is already an author.");
        }


    }

};