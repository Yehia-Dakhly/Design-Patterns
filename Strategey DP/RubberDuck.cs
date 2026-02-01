using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Strategey_DP
{
    public class RubberDuck: Duck
    {
        public override void Display()
        {
            Console.WriteLine("I'm A Rubber Duck & _ &");
        }
        public new void Fly()
        {
            Console.WriteLine("No Wings To Fly!");
        }
        public new void Quck()
        {
            Console.WriteLine("I'm Squacking!");
            Console.Beep(450, 1000);
        }
    }
}
