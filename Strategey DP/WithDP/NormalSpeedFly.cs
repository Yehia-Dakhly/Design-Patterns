using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    internal class NormalSpeedFly : IFlyBehaviour
    {
        public void PerformFly()
        {
            Console.WriteLine("I'm Flying With Normal Speed!");
        }
    }
}
