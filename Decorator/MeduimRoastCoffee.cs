using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    // Concrete Components
    public class MeduimRoastCoffee:Beverage
    {
        public MeduimRoastCoffee()
        {
            Description = "Meduim Roast Coffee";
            Cost = 2.8M;
        }
    }
}
