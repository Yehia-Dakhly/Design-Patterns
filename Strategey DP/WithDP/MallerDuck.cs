using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public class MallerDuck : Duck
    {
        public MallerDuck() : base(new NormalSpeedFly(), new NormalQuck())
        {
        }

        public override void Display()
        {
            Console.WriteLine("I'm Maller Duck!");
        }
    }
}
