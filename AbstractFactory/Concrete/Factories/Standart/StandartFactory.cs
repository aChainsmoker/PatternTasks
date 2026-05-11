using AbstractFactory.Abstract.Factories;
using AbstractFactory.Abstract.Products;
using AbstractFactory.Concrete.Products.Standart;

namespace AbstractFactory.Concrete.Factories.Standart;

public class StandartFactory : CarPartsFactory
{
    public override IEngine CreateEngine()
    {
        return new StandardEngine();
    }

    public override IWheel CreateWheel()
    {
        return new StandardWheel();
    }

    public override ISuspension CreateSuspension()
    {
        return new StandardSuspension();
    }
}