namespace Adapter.Models;

public class Book
{
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public DateOnly ReleaseDate { get; set; }
}