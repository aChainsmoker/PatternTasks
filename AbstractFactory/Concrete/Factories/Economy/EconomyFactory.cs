using AbstractFactory.Abstract.Factories;
using AbstractFactory.Abstract.Products;
using AbstractFactory.Concrete.Products.Economy;

namespace AbstractFactory.Concrete.Factories.Economy;

public class EconomyFactory : CarPartsFactory
{
    public override IEngine CreateEngine()
    {
        return new EconomyEngine();
    }

    public override IWheel CreateWheel()
    {
        return new EconomyWheel();
    }

    public override ISuspension CreateSuspension()
    {
        return new EconomySuspension();
    }
}