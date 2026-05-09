using AbstractFactory.Concrete;
using AbstractFactory.Concrete.Factories.Economy;
using AbstractFactory.Concrete.Factories.Extra;
using AbstractFactory.Concrete.Factories.Standart;
using Adapter;
using Adapter.Models;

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
