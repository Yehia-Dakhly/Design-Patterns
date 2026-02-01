using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public class NormalQuck : IQuckBehaviour
    {
        public void PerformQuck()
        {
            Console.WriteLine("Quck! Quck! Quck!");
            Console.Beep(234, 1000);
        }
    }
}
