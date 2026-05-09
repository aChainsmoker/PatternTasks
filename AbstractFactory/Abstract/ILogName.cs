namespace AbstractFactory.Abstract;

public interface ILogName
{
    public void LogName()
    {
        Console.WriteLine(GetType().Name);
    }
}