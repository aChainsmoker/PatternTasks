using AbstractFactory.Abstract.Factories;
using AbstractFactory.Abstract.Products;
using AbstractFactory.Concrete.Products.Extra;

namespace AbstractFactory.Concrete.Factories.Extra;

public class ExtraFactory : CarPartsFactory
{
    public override IEngine CreateEngine()
    {
        return new ExtraEngine();
    }

    public override IWheel CreateWheel()
    {
        return new ExtraWheel();
    }

    public override ISuspension CreateSuspension()
    {
        return new ExtraSuspension();
    }
}