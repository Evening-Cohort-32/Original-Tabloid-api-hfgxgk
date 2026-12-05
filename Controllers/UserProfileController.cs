using Tabloid.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Tabloid.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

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

    public IActionResult GetUserProfiles()
    {
        return Ok(_dbContext.UserProfiles
        .Include(up => up.IdentityUser)
        .OrderBy(up => up.IdentityUser.UserName)
        .ToList());
    }
}