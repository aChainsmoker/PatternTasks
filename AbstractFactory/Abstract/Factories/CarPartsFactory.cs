using AbstractFactory.Abstract.Products;

namespace AbstractFactory.Abstract.Factories;

public abstract class CarPartsFactory
{
    public abstract IEngine CreateEngine();
    public abstract IWheel CreateWheel();
    public abstract ISuspension CreateSuspension();
}