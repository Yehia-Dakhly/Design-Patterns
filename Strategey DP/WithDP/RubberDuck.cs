using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public class RubberDuck : Duck
    {
        public RubberDuck() : base(new NoFly(), new Squacking())
        {
        }

        public override void Display()
        {
            Console.WriteLine("I'm Rubber Duck!");
        }
    }
}
