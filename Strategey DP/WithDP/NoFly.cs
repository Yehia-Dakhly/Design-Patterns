using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public class NoFly : IFlyBehaviour
    {
        public void PerformFly()
        {
            Console.WriteLine("No Wings To Fly");
        }
    }
}
