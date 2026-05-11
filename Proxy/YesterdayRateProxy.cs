namespace Proxy;

public class YesterdayRateProxy : IYesterdayRate
{
    private decimal? _cachedRate;
    private IYesterdayRate? _yesterdayRate;
    
    public decimal GetRate()
    {
        if (_cachedRate.HasValue)
        {
            Console.WriteLine("Returning cached rate");
            
            return _cachedRate.Value;
        }
        _yesterdayRate ??= new YesterdayRate();
        _cachedRate = _yesterdayRate.GetRate();
        Console.WriteLine("Returning retrieved rate");
        
        return _cachedRate.Value;
    }
}