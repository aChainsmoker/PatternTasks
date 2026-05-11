namespace Proxy;

public class YesterdayRate : IYesterdayRate
{
    public decimal GetRate()
    {
        var random = new Random();
        var rate = random.NextSingle() + random.NextSingle();
        
        return (decimal)rate;
    }
}