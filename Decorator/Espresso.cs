using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    // Concrete Components
    public class Espresso: Beverage
    {
        public Espresso()
        {
            Description = "Espresso Coffee!";
            Cost = 2.6M;
        }
    }
}
