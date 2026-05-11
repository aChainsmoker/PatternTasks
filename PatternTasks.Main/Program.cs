using AbstractFactory.Concrete;
using AbstractFactory.Concrete.Factories.Economy;
using AbstractFactory.Concrete.Factories.Extra;
using AbstractFactory.Concrete.Factories.Standart;
using Adapter;
using Adapter.Models;
using Facade;
using Proxy;

var economyFactory = new EconomyFactory();
var economyCar = new Car(economyFactory);
economyCar.GetSpecification();

var standardFactory = new StandartFactory();
var standardCar = new Car(standardFactory);
standardCar.GetSpecification();

var extraFactory = new ExtraFactory();
var extraCar = new Car(extraFactory);
extraCar.GetSpecification();


var books = new List<Book>()
{
    new Book()
    {
        Title = "Harry Potter and the Philosopher's Stone",
        Author = "J. K. Rowling",
        ReleaseDate = new DateOnly(1997, 06, 26),
    },
    new Book()
    {
        Title = "Harry Potter and the Chamber of Secrets",
        Author = "J. K. Rowling",
        ReleaseDate = new DateOnly(1998, 07, 02),
    },
    new Book()
    {
        Title = "Harry Potter and the Prisoner of Azkaban",
        Author = "J. K. Rowling",
        ReleaseDate = new DateOnly(1999, 07, 08),
    }
};

var library = new Library(books);
var adapter = new LibraryToBookAnalyzerAdapter();
var oldestBook = adapter.GetOldestBook(library.GetBooksXml());
Console.WriteLine(oldestBook.Title);


var videoFiles = new VideoFile[]
{
    new VideoFile("file1"),
    new VideoFile("file2"),
    new VideoFile("file3"),
};
var videoConverter = new VideoConverter();
var simpleConverter = new SimpleConverter(videoConverter, videoFiles);
simpleConverter.Convert("file1", "mpeg4");
Console.WriteLine($"{videoFiles[0].FileName} in codec {videoFiles[0].Codec.GetType().Name}");
simpleConverter.Convert("file2", "ogg");
Console.WriteLine($"{videoFiles[1].FileName} in codec {videoFiles[1].Codec.GetType().Name}");
try
{
    simpleConverter.Convert("file3", "asd");
}
catch (ArgumentNullException e)
{
    Console.WriteLine("No such file was found");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}


var yesterdayRate = new YesterdayRateProxy();
Console.WriteLine(yesterdayRate.GetRate());
Console.WriteLine(yesterdayRate.GetRate());
