using System.Xml.Serialization;
using Adapter.Models;

namespace Adapter;

public class Library
{
    private readonly List<Book> _books;

    public Library(List<Book> books)
    {
        _books = books;
    }

    public string GetBooksXml()
    {
        var serializer = new XmlSerializer(typeof(List<Book>));
        using var stringWriter = new StringWriter();
        serializer.Serialize(stringWriter, _books);
        
        return stringWriter.ToString();
    }
}