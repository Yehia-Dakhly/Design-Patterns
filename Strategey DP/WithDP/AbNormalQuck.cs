using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public class AbNormalQuck : IQuckBehaviour
    {
        public void PerformQuck()
        {
            Console.WriteLine("I'm AbNormal Qucking!......!");
            Console.Beep(400, 3000);
        }
    }
}
