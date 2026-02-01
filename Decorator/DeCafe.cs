using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    // Concrete Components
    public class DeCafe:Beverage
    {
        public DeCafe()
        {
            Description = "DeCafe";
            Cost = 2.7M;
        }
    }
}
