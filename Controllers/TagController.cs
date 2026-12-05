using Microsoft.AspNetCore.Mvc;
using Tabloid.Data;
using Tabloid.Models;
using Tabloid.Models.DTOs;

namespace Tabloid.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagController : ControllerBase
{
    private readonly TabloidDbContext _context;

    public TagController(TabloidDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var tags = _context.Tags
            .Select(t => new TagResponse(t.Id, t.Name))
            .ToList();

        return Ok(tags);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var tag = _context.Tags.Find(id);
        if (tag == null)
        {
            return NotFound();
        }

        return Ok(new TagResponse(tag.Id, tag.Name));
    }

    [HttpPost]
    public IActionResult Create(TagRequest request)
    {
        var tag = new Tag
        {
            Name = request.Name
        };

        _context.Tags.Add(tag);
        _context.SaveChanges();

        return CreatedAtAction(
            nameof(GetById),
            new { id = tag.Id },
            new TagResponse(tag.Id, tag.Name));
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TagRequest request)
    {
        var tag = _context.Tags.Find(id);
        if (tag == null)
        {
            return NotFound();
        }

        tag.Name = request.Name;
        _context.SaveChanges();

        return Ok(new TagResponse(tag.Id, tag.Name));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var tag = _context.Tags.Find(id);
        if (tag == null)
        {
            return NotFound();
        }

        _context.Tags.Remove(tag);
        _context.SaveChanges();

        return NoContent();
    }
}
