using Microsoft.AspNetCore.Mvc;
using Tabloid.Data;
using Tabloid.Models;
using Tabloid.Models.DTOs;

namespace Tabloid.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly TabloidDbContext _context;

    public CategoryController(TabloidDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var categories = _context.Categories
            .Select(c => new CategoryResponse(c.Id, c.Name))
            .ToList();

        return Ok(categories);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var category = _context.Categories.Find(id);
        if (category == null)
        {
            return NotFound();
        }

        return Ok(new CategoryResponse(category.Id, category.Name));
    }

    [HttpPost]
    public IActionResult Create(CategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name
        };

        _context.Categories.Add(category);
        _context.SaveChanges();

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.Id },
            new CategoryResponse(category.Id, category.Name));
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, CategoryRequest request)
    {
        var category = _context.Categories.Find(id);
        if (category == null)
        {
            return NotFound();
        }

        category.Name = request.Name;
        _context.SaveChanges();

        return Ok(new CategoryResponse(category.Id, category.Name));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var category = _context.Categories.Find(id);
        if (category == null)
        {
            return NotFound();
        }

        _context.Categories.Remove(category);
        _context.SaveChanges();

        return NoContent();
    }
}