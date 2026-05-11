using AbstractFactory.Abstract.Factories;
using AbstractFactory.Abstract.Products;

namespace AbstractFactory.Concrete;

public class Car
{
    private IEngine _engine;
    private IWheel _wheel;
    private ISuspension _suspension;

    public Car(CarPartsFactory factory)
    {
        _engine = factory.CreateEngine();
        _wheel = factory.CreateWheel();
        _suspension = factory.CreateSuspension();
    }

    public void GetSpecification()
    {
        Console.WriteLine(_engine.GetType().Name);
        Console.WriteLine(_wheel.GetType().Name);
        Console.WriteLine(_suspension.GetType().Name);
    }
}