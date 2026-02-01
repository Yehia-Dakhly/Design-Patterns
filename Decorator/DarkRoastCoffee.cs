using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    public class DarkRoastCoffee: Beverage
    {
        public DarkRoastCoffee()
        {
            Description = "Dark Roast Coffee";
            Cost = 3.1M;
        }
    }
}
