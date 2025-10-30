using System;
public interface IBeverage
{
    double GetCost();
    string GetDescription();
}
public class Coffee : IBeverage
{
    public double GetCost() => 450.0;
    public string GetDescription() => "Кофе";
}
public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;
    public BeverageDecorator(IBeverage beverage) => _beverage = beverage;
    public virtual double GetCost() => _beverage.GetCost();
    public virtual string GetDescription() => _beverage.GetDescription();
}
public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost() => base.GetCost() + 100.0;
    public override string GetDescription() => base.GetDescription() + ", Молоко";
}
public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost() => base.GetCost() + 50.0;
    public override string GetDescription() => base.GetDescription() + ", Сахар";
}
public class ChocolateDecorator : BeverageDecorator
{
    public ChocolateDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost() => base.GetCost() + 80.0;
    public override string GetDescription() => base.GetDescription() + ", Шоколад";
}
public class VanillaDecorator : BeverageDecorator
{
    public VanillaDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost() => base.GetCost() + 75.0;
    public override string GetDescription() => base.GetDescription() + ", Ваниль";
}
public class CinnamonDecorator : BeverageDecorator
{
    public CinnamonDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost() => base.GetCost() + 40.0;
    public override string GetDescription() => base.GetDescription() + ", Корица";
}
class Program
{
    static void Main()
    {
        IBeverage beverage = new Coffee();
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");
        beverage = new MilkDecorator(beverage);
        beverage = new SugarDecorator(beverage);
        beverage = new ChocolateDecorator(beverage);
        beverage = new VanillaDecorator(beverage);
        beverage = new CinnamonDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");
    }
}