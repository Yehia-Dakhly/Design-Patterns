using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    internal class Squacking : IQuckBehaviour
    {
        public void PerformQuck()
        {
            Console.WriteLine("Squacking! Squacking!");
            Console.Beep(132, 1800);
        }
    }
}
