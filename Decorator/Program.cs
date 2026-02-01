namespace Decorator_DP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Beverage Coffee = new Espresso();
            Milk CoffeeWithMilk = new Milk(Coffee);
            Caramel CoffeeWithMilkWithCaramel = new Caramel(CoffeeWithMilk);
            Console.WriteLine(CoffeeWithMilk);
            Console.WriteLine(CoffeeWithMilkWithCaramel);
        }
    }
}
