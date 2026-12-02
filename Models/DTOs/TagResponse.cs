namespace Tabloid.Models.DTOs;


public class TagResponse
{
    public TagResponse(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; init; }
    public string Name { get; init; }
}
