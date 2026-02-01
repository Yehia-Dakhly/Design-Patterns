using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    internal class Decorator : Beverage
    {
        protected readonly Beverage _beverage;

        public Decorator(Beverage beverage)
        {
            _beverage = beverage;
        }
    }
}
