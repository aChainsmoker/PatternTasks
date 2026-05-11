using System.Text.Json;
using Adapter.Models;

namespace Adapter;

public class BookAnalyzer
{
    public virtual Book GetOldestBook(string booksJson)
    {
        var books = JsonSerializer.Deserialize<Book[]>(booksJson);
        
        if(books == null || books.Length == 0)
            throw new NullReferenceException("No books found");
        
        return books.OrderBy(b => b.ReleaseDate).First();
    }
}