using Abstract_Factory.Car_Factories;

namespace Abstract_Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IFactory factory = new ConcreteFactory01();
            F1CarClient client = new F1CarClient(factory);
            client.Assemble();
        }
    }
}
