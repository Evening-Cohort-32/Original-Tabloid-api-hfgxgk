namespace Tabloid.Models.DTOs;


public class CategoryResponse
{
    public CategoryResponse(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; init; }
    public string Name { get; init; }
}
