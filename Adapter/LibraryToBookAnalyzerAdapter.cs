using System.Text.Json;
using System.Xml.Serialization;
using Adapter.Models;

namespace Adapter;

public class LibraryToBookAnalyzerAdapter : BookAnalyzer
{
    public override Book GetOldestBook(string booksXml)
    {
        var serializer = new XmlSerializer(typeof(Book[]));
        using var stringReader = new StringReader(booksXml);
        var books = serializer.Deserialize(stringReader) as Book[];
        
        var booksJson = JsonSerializer.Serialize(books);
        
        return base.GetOldestBook(booksJson);
    }
}