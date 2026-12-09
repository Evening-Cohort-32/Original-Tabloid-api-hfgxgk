using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace Tabloid.Models.DTOs;

public class UserProfileDTO
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string UserName { get; set; }

    public string Email { get; set; }

    public DateTime CreateDateTime { get; set; }

    public string ImageLocation { get; set; }

    public List<string> Roles { get; set; }
    public string IdentityUserId { get; set; }
    public bool IsAdmin { get; set; }

    public string FullName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }
    public bool IsActive { get; set; }

}