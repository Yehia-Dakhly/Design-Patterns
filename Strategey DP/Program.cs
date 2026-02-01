using Strategey_DP.WithDP;

namespace Strategey_DP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Strategey_DP.WithDP.MallerDuck mallerDuck = new Strategey_DP.WithDP.MallerDuck();
            mallerDuck.Display();
            mallerDuck.Swim();
            mallerDuck.Quck();
            mallerDuck.Fly(new NormalSpeedFly().PerformFly);

            Console.WriteLine("***********************************************");

            Strategey_DP.WithDP.RubberDuck rubberDuck = new Strategey_DP.WithDP.RubberDuck();
            rubberDuck.Display();
            rubberDuck.Swim();
            rubberDuck.Quck();
            rubberDuck.Fly(() => Console.WriteLine("No Wings To Fly! :("));
            //rubberDuck.Fly(() => Console.WriteLine("I'm Fly With Normal Speed!"));
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("------------- Hunting Mode Is On --------------");
            mallerDuck.FlyBehaviour = new RocketSpeedFly();
            mallerDuck.QuckBehaviour = new AbNormalQuck();
            mallerDuck.Fly(() => Console.WriteLine("Flying With Rocket Speed!"));
            mallerDuck.Quck();
        }
    }
}
